A frog is trying to cross a river. Across the river lie stones, and `stones` lists their positions, in units from the bank, in strictly increasing order. The frog starts on the first stone, and the first stone is always at position 0. The frog wins by landing on the last stone. It can only land on stones, and it can only move forward.

The frog's first jump must be exactly 1 unit long. After a jump of `k` units, its next jump must be `k - 1`, `k`, or `k + 1` units long. A jump of 0 units is never allowed, so the frog always moves forward.

Return `true` if the frog can land on the last stone, and `false` otherwise.

## Constraints

- `2 <= stones.length <= 2000`
- `0 <= stones[i] <= 2^31 - 1`
- `stones[0] == 0`
- `stones` is sorted in strictly increasing order.
