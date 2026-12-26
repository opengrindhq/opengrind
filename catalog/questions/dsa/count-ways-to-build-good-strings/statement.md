You start with an empty string and build it up by adding blocks to its end. There are two kinds of block:

- a zero block, which is `zero` copies of the character `0`;
- a one block, which is `one` copies of the character `1`.

You can add blocks in any order, and use each kind as many times as you like.

A good string is one you can build this way whose length is between `low` and `high`, both included.

<figure data-figure="question"></figure>

Return how many different good strings there are, or 0 if there are none. The count can be huge, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= low <= high <= 10^5`
- `1 <= zero, one <= low`
