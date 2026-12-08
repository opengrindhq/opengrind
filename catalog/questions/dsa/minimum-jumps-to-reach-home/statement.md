A bug starts at spot 0 on a straight line of numbered spots. Its home is at spot `x`.

Every move is one of two jumps:

- A forward jump of exactly `a` spots.
- A backward jump of exactly `b` spots.

Two more rules apply. The bug can't make two backward jumps in a row. And it can't land on any spot listed in `forbidden`. It may jump past its home, but it can't go below spot 0.

Return the fewest jumps that land the bug on `x`, or `-1` if no sequence of jumps does.

## Constraints

- `1 <= forbidden.length <= 1000`
- `1 <= a, b, forbidden[i] <= 2000`
- `0 <= x <= 2000`
- Every value in `forbidden` is different.
- Spot `x` is not in `forbidden`.
