import fs from 'node:fs';
import http from 'node:http';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.dirname(fileURLToPath(import.meta.url));
const types = {
  '.html': 'text/html; charset=utf-8', '.js': 'text/javascript; charset=utf-8',
  '.css': 'text/css; charset=utf-8', '.svg': 'image/svg+xml', '.png': 'image/png',
  '.webp': 'image/webp', '.mp3': 'audio/mpeg', '.mp4': 'video/mp4',
  '.woff': 'font/woff', '.woff2': 'font/woff2', '.ttf': 'font/ttf', '.json': 'application/json'
};
const port = Number(process.argv[2] ?? 5183);
http.createServer((request, response) => {
  const method = request.method;
  if (method !== 'GET' && method !== 'HEAD') {
    response.writeHead(405, {Allow:'GET, HEAD'}).end();
    return;
  }
  try {
    const url = new URL(request.url, 'http://localhost');
    const local = decodeURIComponent(url.pathname);
    const target = path.resolve(root, local === '/' ? 'index.html' : './' + local.slice(1));
    if (!target.startsWith(root + path.sep)) { response.writeHead(403).end(); return; }
    const file = fs.statSync(target, {throwIfNoEntry:false});
    if (!file?.isFile()) { response.writeHead(404).end(); return; }
    const headers = {'Content-Type':types[path.extname(target)] ?? 'application/octet-stream', 'Accept-Ranges':'bytes'};
    let start = 0;
    let end = file.size - 1;
    if (request.headers.range) {
      const parts = /^bytes=(\d*)-(\d*)$/.exec(request.headers.range);
      if (parts?.[1]) {
        start = Number(parts[1]);
        if (parts[2]) end = Math.min(end, Number(parts[2]));
      } else if (parts?.[2]) {
        start = Math.max(0, file.size - Number(parts[2]));
      }
      if (!parts || (!parts[1] && !parts[2]) || start > end) {
        response.writeHead(416, {'Content-Range':'bytes */' + file.size}).end();
        return;
      }
      headers['Content-Range'] = 'bytes ' + start + '-' + end + '/' + file.size;
    }
    headers['Content-Length'] = end - start + 1;
    response.writeHead(request.headers.range ? 206 : 200, headers);
    if (method === 'HEAD' || file.size === 0) response.end();
    else fs.createReadStream(target, {start, end}).on('error', () => response.destroy()).pipe(response);
  } catch { response.writeHead(400).end(); }
}).listen(port, '127.0.0.1', () => console.log('NIGHTWATCH em http://127.0.0.1:' + port));
