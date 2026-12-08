## Best zigzag ending at each value

Give every value two numbers. `up` is the length of the longest zigzag that ends at this value with a step up. `down` is the same with a step down. For the first value, both are 1.

For each later value, look back at every earlier value. If the new value is higher, the zigzag can extend an earlier one that ended with a step down. If it is lower, extend one that ended with a step up. Equal values extend nothing. The answer is the largest `up` or `down` seen.

This checks every pair, so the time is O(n²) and the extra space is O(n). With at most 1000 values, that is about half a million checks, which is fast enough here. It is a good way to be sure of the idea before shortening it.

## Count the turns

The `pairs-dp` version shows that only the last direction matters. So the list does not need to be checked in pairs. Walk the values once, and keep two lengths: `up` and `down`.

- A step up means the zigzag can now end on an up step. Set `up` to `down + 1`.
- A step down does the same in reverse. Set `down` to `up + 1`.
- An equal neighbour changes nothing, because it is neither up nor down.

On example 1, `3, 8, 2, 9, 9, 1`:

- `3 → 8` goes up: `up = 2`.
- `8 → 2` goes down: `down = 3`.
- `2 → 9` goes up: `up = 4`.
- `9 → 9` is flat: nothing changes.
- `9 → 1` goes down: `down = 5`.

The answer is `max(up, down) = 5`.

Time is O(n) and the extra space is O(1), since only two lengths are kept.
