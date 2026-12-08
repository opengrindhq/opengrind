## Try every set of values to keep

Start with the distinct values. A set of values works when no two of them are one apart, because those two would delete each other. Each working set earns the total of all copies of its values. Try every set and keep the best. Every set is checked, so the answer is right, but with up to 20,000 numbers there can be thousands of distinct values, and the number of sets doubles with each one: O(2^d × d) time, where d is the number of distinct values.

## Points by value, then a walk along the values

Every copy of a value is taken or lost together, so add up the points for each value first: its value times its count.

After that the problem is a line of values. A value can be taken only if the value just below it is not. Walk the values from smallest to largest. At each value there are two choices. Skip it, and the best total stays the same as the value before. Or take it, which adds its points to the best total from two values back, since the value just below is now off limits. Keep the larger of the two.

Walk through example 1, `nums = [5, 1, 1, 4]`. The points by value are 1 → 2, 4 → 4, 5 → 5:

| Value | Points here | Best up to two values back | Best up to one value back | Best up to this value |
|---|---|---|---|---|
| 1 | 2 | 0 | 0 | 2 |
| 2 | 0 | 0 | 2 | 2 |
| 3 | 0 | 2 | 2 | 2 |
| 4 | 4 | 2 | 2 | 6 |
| 5 | 5 | 2 | 6 | 7 |

The answer is 7: take the 5 and both 1s. The 4 is skipped, because the 5 would delete it.

The walk visits each value once, and the points list holds one slot per value, so this is O(n + V) time and O(V) space, where V is the largest value.
