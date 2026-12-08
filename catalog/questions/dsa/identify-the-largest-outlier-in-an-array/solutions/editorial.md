## Try every pair as sum element and outlier

Pick two different positions. Call one the sum element and the other the outlier. The remaining values are the special numbers, and they must add up to the sum element. Work out the rest of the total from the sum of the whole array, check the condition, and keep the largest valid outlier. Checking a pair takes constant time, but there are about `n^2` pairs, so this is O(n^2) time and O(1) space. It is correct, just quadratic.

## Count values and check each candidate sum

The whole array adds up to the special numbers, plus the sum element, plus the outlier. The special numbers add up to the sum element. So the total equals twice the sum element plus the outlier. That means that once you pick a value `t` as the sum element, the outlier is forced: it must be `total - 2t`.

So try each distinct value as the sum element. Work out the outlier it forces. Keep it only if it appears in the array, and only if it is a different element: when the outlier equals `t`, the value must appear at least twice. Among the valid candidates, keep the largest.

Walk through `nums = [7, 1, 2, 4, 20]`. The total is 34.

| Sum element `t` | Forced outlier `34 - 2t` | Present, at another index? | Kept |
|---|---|---|---|
| 7 | 20 | yes | 20 |
| 1 | 32 | no | |
| 2 | 30 | no | |
| 4 | 26 | no | |
| 20 | -6 | no | |

The only valid candidate is 20, so the answer is 20.

Counting the values takes O(n) time, and checking each distinct value takes constant time, so the whole method is O(n) time and O(n) space for the counts.
