## Check every pair

Compare each pair of positions `i < j`, and count the pairs whose values add up to the target. This is simple and always right. But 100,000 values make about 5 billion pairs, so it is O(n^2) time, O(1) space.

## Count earlier partners as you go

Read the array once from left to right. For each value, its partner is the target minus the value. Every earlier position holding that partner makes a pair with the current position. So the count for the current position is the number of earlier copies of its partner.

Keep a map from each value to how many times it has appeared so far. For each value, read the partner count first, then record the value. Reading first is what stops a value from pairing with itself.

On the first example, `nums = [1, 5, 7, -1, 5]` with `target = 6`:

| Position | Value | Partner needed | Earlier copies of partner | Running count |
|---|---|---|---|---|
| 0 | 1 | 5 | 0 | 0 |
| 1 | 5 | 1 | 1 (position 0) | 1 |
| 2 | 7 | -1 | 0 | 1 |
| 3 | -1 | 7 | 1 (position 2) | 2 |
| 4 | 5 | 1 | 1 (position 0) | 3 |

The answer is 3. The pairs are positions 0 and 1, positions 2 and 3, and positions 0 and 4.

Each value is handled once, and each map lookup or update takes constant time on average, so this is O(n) time. The map holds one entry per distinct value, so it is O(n) space. The answer can reach about 5 billion, so use a 64-bit integer for the count.
