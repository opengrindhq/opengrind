## Pattern

One pass that counts, for each item, how many items on the wrong side sit before it.

## Key insight

A swap of two neighbours that are black then white fixes exactly one out-of-order pair, and it never fixes more than one. The row is in order when no such pair is left. So the fewest steps equals the number of pairs where a black ball stands to the left of a white ball. Each white ball contributes how many black balls are to its left.

## Questions that lead there

1. In the finished row, where does each colour sit? In the starting row, which pairs are out of place?
2. Can one swap of two neighbours fix more than one out-of-place pair? Can it fix none?
3. So the fewest steps is a count of what?
4. How could you count those pairs in one pass, without listing them?
5. What do you need to remember as you walk the row?

## Traps

- **Adding up each black ball's distance to the right end.** Ask: "Do black balls get in each other's way?" Let them run `black-white-black`.
- **Starting the count again after each white ball.** Ask: "Does a black ball stop mattering once a white ball has passed it?" Let them run `block-then-two-white`.

## Prerequisites

- Scanning a string once and keeping a running count.
- Seeing that a swap of neighbours changes the number of out-of-order pairs by exactly one.
