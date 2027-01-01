People `0` to `n - 1` stand in a line. Some of them are already sick. Their positions are given in `sick`, sorted from smallest to largest.

Each step, one healthy person who stands next to a sick person catches the infection. This goes on until everyone is sick.

An infection order is the list of healthy people in the order they catch it. The people who were sick at the start are not part of the list.

<figure data-figure="question"></figure>

Return how many different infection orders are possible. The count can be very large, so return it modulo `10^9 + 7`.

## Constraints

- `2 <= n <= 10^5`
- `1 <= sick.length <= n - 1`
- `0 <= sick[i] <= n - 1`
- `sick` is sorted in increasing order, with no repeats.
