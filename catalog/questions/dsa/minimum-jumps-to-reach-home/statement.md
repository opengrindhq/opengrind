A bug starts at spot 0 on a line of numbered spots. Its home is spot `x`. It moves only by jumping:

- A forward jump moves it exactly `a` spots up the line.
- A backward jump moves it exactly `b` spots down the line.

<figure data-figure="question"></figure>

It can't make two backward jumps in a row. It can't land on a spot listed in `forbidden`, though it may jump over one. It can't go below spot 0, but it may go past its home.

Return the fewest jumps that land the bug on `x`, or `-1` if it can't get there. If `x` is 0, the bug is already home, so the answer is 0.

## Constraints

- `1 <= forbidden.length <= 1000`
- `1 <= a, b, forbidden[i] <= 2000`
- `0 <= x <= 2000`
- Every value in `forbidden` is different.
- Spot `x` is not in `forbidden`.
