A frog wants to cross a river by jumping from stone to stone. `stones` lists the positions of the stones, in units from the bank, in strictly increasing order. The frog starts on the first stone, which is always at position 0. It can only land on stones, and it can only jump forward.

- The first jump must be exactly 1 unit.
- After a jump of `k` units, the next jump must be `k - 1`, `k` or `k + 1` units, and at least 1 unit.

Return `true` if the frog can land on the last stone, and `false` otherwise.

The picture shows the first example. A number is a stone at that position, and a wave is water.

<figure data-figure="question"></figure>

## Constraints

- `2 <= stones.length <= 2000`
- `0 <= stones[i] <= 2^31 - 1`
- `stones[0] == 0`
- `stones` is sorted in strictly increasing order.
