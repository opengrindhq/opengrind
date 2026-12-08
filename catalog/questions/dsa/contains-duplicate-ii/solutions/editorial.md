## Check each position against the next k

Take each position in turn, and compare its value with the values at the next `k` positions, stopping at the end of the array. If a match is found, the answer is `true`.

This is correct, because it checks every pair within distance `k`. But each of the `n` positions can look at up to `k` others, so it takes O(n * k) time. When both are near 100,000, that is far too many steps. It uses O(1) extra space.

## Remember where each value last appeared

Walk the array once and keep a map from each value to the position where it last appeared. At position `i`, look up the value. If it is in the map and `i` minus the stored position is at most `k`, the answer is `true`. Either way, store `i` as the new last position for that value.

Only the most recent earlier copy matters. If an older copy is within `k`, so is a newer one, and a newer copy is never farther away. Each position is handled once, so it takes O(n) time and O(n) space for the map.

On the first example, `[6, 0, 4, 0, 6]` with `k = 2`:

| Position | Value | Last seen before | Gap | Within 2? |
|---|---|---|---|---|
| 0 | 6 | none | | no |
| 1 | 0 | none | | no |
| 2 | 4 | none | | no |
| 3 | 0 | 1 | 2 | yes |

The answer is `true` at position 3. The two 6s are 4 apart, but the check stops first.
