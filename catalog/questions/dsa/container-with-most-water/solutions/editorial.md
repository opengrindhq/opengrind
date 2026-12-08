## Measure every pair

Any two walls `i < j` make a tank of width `j - i` and height `min(heights[i], heights[j])`. Checking all pairs is correct and simple, but it's about 5 billion pairs for 100,000 walls: O(n²) time, O(1) space.

## Close in from the shorter end

Start with the widest possible tank, between the first and the last wall. Say the left wall is the shorter one.

Now think about every other tank that uses that left wall. Its partner would be some wall closer in, so the tank is narrower. Its height is still capped by the left wall, so it's no taller. None of those tanks can beat the one we just measured. The left wall is finished: step past it.

Do the same with the new pair, always stepping past the shorter end, until the two ends meet. When the heights are equal, stepping past either one is safe, for the same reason.

On the first example, `heights = [3, 7, 2, 5, 8, 1]`:

| Left wall | Right wall | Width × height | Best | Step past |
|---|---|---|---|---|
| 0 (height 3) | 5 (height 1) | 5 × 1 = 5 | 5 | right |
| 0 (height 3) | 4 (height 8) | 4 × 3 = 12 | 12 | left |
| 1 (height 7) | 4 (height 8) | 3 × 7 = 21 | 21 | left |
| 2 (height 2) | 4 (height 8) | 2 × 2 = 4 | 21 | left |
| 3 (height 5) | 4 (height 8) | 1 × 5 = 5 | 21 | left |

Each step drops one wall, so there are `n - 1` steps: O(n) time, O(1) space.
