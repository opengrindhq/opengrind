## Try every triple

Multiply every set of three different positions and keep the largest product. This is correct, but for 10,000 values there are about 1.7 × 10¹¹ triples, which is O(n³) time. Space is O(1).

## Sort, then compare two candidates

Sort the values. The best triple is one of two kinds. Either it is the three largest values, or it is the two smallest values with the largest value. The two smallest can be both negative, and then their product is positive. Compare those two products and keep the larger. Sorting takes O(n log n) time.

## Track the extremes in one pass

The winning triple is always one of those two kinds, so only five values matter: the three largest and the two smallest. Scan the array once and keep those five. Insert each value into the right slot of the top three, and of the bottom two, as you meet it. At the end, compare the two candidate products. Time is O(n), space is O(1).

Walk through `[-10, -9, 2, 5]`:

| Value | Top three (largest first) | Two smallest (smallest first) |
|---|---|---|
| -10 | -10 | -10 |
| -9 | -9, -10 | -10, -9 |
| 2 | 2, -9, -10 | -10, -9 |
| 5 | 5, 2, -9 | -10, -9 |

The candidates are 5 × 2 × (-9) = -90 and (-10) × (-9) × 5 = 450. The answer is 450.
