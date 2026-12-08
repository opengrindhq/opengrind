## Compare each element with everything to its right

For each element, look at every element after it. If none is as large, it is a leader. This is correct and easy to write, but for 100,000 elements it means about five billion comparisons in the worst case. O(n²) time, O(1) extra space.

## Scan from the right

The rightmost element is always a leader. Walk from the right, keeping the largest value seen so far. An element is a leader exactly when it is strictly larger than that value, because that value is the largest thing to its right.

Collect the leaders as you go, then reverse them so they come out in array order. O(n) time, O(n) space for the result.

Walkthrough on `nums = [7, 3, 8, 2, 6]`:

| Index | Value | Largest to the right | Leader? |
|---|---|---|---|
| 4 | 6 | none | yes, becomes the largest |
| 3 | 2 | 6 | no |
| 2 | 8 | 6 | yes, becomes the largest |
| 1 | 3 | 8 | no |
| 0 | 7 | 8 | no |

Collected leaders are 6 and 8. Reversed, the answer is 8, 6.
