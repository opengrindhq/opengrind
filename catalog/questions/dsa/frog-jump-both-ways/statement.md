A frog sits on the first stone in a river. It must get to the last stone, then come back to the first.

The list `stones` holds the position of each stone, in strictly increasing order. The frog always jumps from one stone to another, and may skip stones. The length of a jump is the distance between its two stones.

During the whole trip, out and back, the frog may land on each stone at most once. It starts on the first stone and lands there only once, at the end.

The cost of a trip is the length of its longest jump. Return the smallest possible cost.

<figure data-figure="question"></figure>

## Constraints

- `2 <= stones.length <= 10^5`
- `0 <= stones[i] <= 10^9`
- `stones[0] == 0`
- `stones` is sorted in strictly increasing order.
