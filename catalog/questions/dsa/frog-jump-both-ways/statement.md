A frog starts on the first of a row of stones. It must reach the last stone, then return to the first.

The list `stones` gives the positions of the stones along a river, in strictly increasing order. The frog jumps from stone to stone. The length of a jump is the distance between the two stones it connects. The cost of a whole trip is the length of its longest jump.

Each stone can be landed on at most once during the whole trip. The first stone is the one exception, since the trip starts and ends there. The frog may skip stones.

Return the least possible cost of a trip.

## Constraints

- `2 <= stones.length <= 10^5`
- `0 <= stones[i] <= 10^9`
- `stones[0] == 0`
- `stones` is sorted in strictly increasing order.
