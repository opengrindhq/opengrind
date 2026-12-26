Write a positive integer `n` in binary and look at its 1 bits. Each bit has a position, counted from the right starting at 0.

<figure data-figure="question"></figure>

Two 1 bits are neighbours when no other 1 bit lies between them. There may be zeros between them, or nothing at all. The distance between two neighbours is the difference of their positions.

Return the largest distance between any two neighbouring 1 bits. If `n` has only one 1 bit, return 0.

## Constraints

- `1 <= n <= 10^9`
