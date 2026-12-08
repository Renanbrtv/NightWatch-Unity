using UnityEngine;

namespace NightWatch
{
    [RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
    public sealed class CaioController : MonoBehaviour
    {
        [SerializeField] private Texture2D idleSheet;
        [SerializeField] private Texture2D walkSheet;
        [SerializeField, Min(0.1f)] private float speed = 2.7f;

        private Sprite[] idle;
        private Sprite[] walk;
        private Rigidbody2D body;
        private SpriteRenderer display;
        private Vector2 input;
        private int row = 2;
        private float walkTime;

        public void SetSheets(Texture2D idleTexture, Texture2D walkTexture)
        {
            idleSheet = idleTexture;
            walkSheet = walkTexture;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            display = GetComponent<SpriteRenderer>();
            idle = Slice(idleSheet);
            walk = Slice(walkSheet);
            display.sprite = idle[8];
        }

        private void Update()
        {
            input = new Vector2(
                Axis(KeyCode.D, KeyCode.RightArrow, KeyCode.A, KeyCode.LeftArrow),
                Axis(KeyCode.W, KeyCode.UpArrow, KeyCode.S, KeyCode.DownArrow));
            if (input == Vector2.zero)
            {
                walkTime = 0f;
                display.sprite = idle[row * 4];
                return;
            }

            row = Mathf.Abs(input.x) > Mathf.Abs(input.y)
                ? (input.x > 0f ? 0 : 1)
                : (input.y < 0f ? 2 : 3);
            walkTime += Time.deltaTime;
            display.sprite = walk[row * 4 + Mathf.FloorToInt(walkTime / 0.12f) % 4];
        }

        private void FixedUpdate()
        {
            body.MovePosition(body.position + input.normalized * (speed * Time.fixedDeltaTime));
        }

        private static float Axis(KeyCode plus, KeyCode plusArrow, KeyCode minus, KeyCode minusArrow)
        {
            return (Input.GetKey(plus) || Input.GetKey(plusArrow) ? 1f : 0f)
                - (Input.GetKey(minus) || Input.GetKey(minusArrow) ? 1f : 0f);
        }

        private static Sprite[] Slice(Texture2D atlas)
        {
            var frames = new Sprite[16];
            for (int row = 0; row < 4; row++)
            {
                for (int column = 0; column < 4; column++)
                {
                    int left = Mathf.RoundToInt(column * atlas.width / 4f);
                    int right = Mathf.RoundToInt((column + 1) * atlas.width / 4f);
                    int top = Mathf.RoundToInt(row * atlas.height / 4f);
                    int bottom = Mathf.RoundToInt((row + 1) * atlas.height / 4f);
                    frames[row * 4 + column] = Sprite.Create(atlas,
                        new Rect(left, atlas.height - bottom, right - left, bottom - top),
                        new Vector2(0.5f, 0.085f), (bottom - top) / 2f, 0, SpriteMeshType.FullRect);
                }
            }
            return frames;
        }

        private void OnDestroy()
        {
            if (idle != null) foreach (Sprite sprite in idle) Destroy(sprite);
            if (walk != null) foreach (Sprite sprite in walk) Destroy(sprite);
        }
    }
}
