## Swap neighbours until every ball is in place

Every white ball has to get past the black balls on its left, but only neighbours can change places. It is hard to see how many steps that takes in all. So start by doing it.

Scan the row from the left. Whenever a black ball stands right before a white ball, swap them and count one step. Repeat the scan until a whole scan finds nothing to swap.

The picture below runs this on `1100`. The grid has one cell for every black ball paired with every white ball. Watch how many cells each swap turns green.

<figure data-figure="every-swap"></figure>

It is always one. A swap changes the order of the two balls it moves and of no other pair. The count is right, but the work is heavy. A row of 100,000 balls can need 2.5 billion swaps. In the worst case that is O(n²) time, and the copy of the row takes O(n) space.

## Add up what each white ball must pass

The swaps themselves are not needed, only how many there are. Call a black ball anywhere to the left of a white ball an out-of-order pair. The answer is the number of those pairs, so we can count them in the row as it was given.

Each white ball is in one such pair for every black ball on its left. So scan once and keep two numbers: the black balls so far and the steps so far. A black ball raises the first. A white ball adds the first to the second.

The picture below runs this on the same row and the same grid. A whole column now turns green at once.

<figure data-figure="one-scan"></figure>

Two kinds of ball cost nothing. A white ball with no black ball before it, as at the start of `0110`, adds 0. A black ball after the last white ball, as in `1001`, is never added.

### Why this is the fewest

One swap fixes at most one out-of-order pair, so no plan can use fewer steps than there are pairs. And we never need more. While such a pair is left, somewhere a black ball stands right before a white one. Swapping those two fixes one pair and breaks none.

This is known as counting inversions: pairs of items that stand in the wrong order.

### Two ways to get it wrong

The first adds up each black ball's distance to the end of the row. On `1001` that gives 3, but the answer is 2.

<figure data-figure="too-far"></figure>

The second sets the count of black balls back to 0 after each white ball. On `11100` that gives 3, but the answer is 6.

<figure data-figure="forgets"></figure>

### Cost

Each ball is read once, so this is O(n) time. Two numbers are kept, so it is O(1) space. The most steps come from 50,000 black balls followed by 50,000 white ones: 50,000 × 50,000 is 2.5 billion. That is too big for a 32-bit integer, so keep the total in a 64-bit one.
