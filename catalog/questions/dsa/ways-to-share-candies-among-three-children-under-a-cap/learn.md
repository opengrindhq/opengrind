## Pattern

Fix one choice, then count the rest directly: loop over one child's share and work out how many shares the next child can have.

## Key insight

With the first child's share fixed, the second child's share settles the third's. The shares that work run from a least to a most with no gaps, so `most - least + 1` counts them all at once.

## Questions that lead there

1. Show `question`. Are those two ways the same or different, and why?
2. If you know what the first two children get, what does the third child get?
3. How would you count the ways with no cleverness at all? How many pairs of shares is that for a limit of 50?
4. Show `one-row` up to the shares. The first child took 1. Which of these columns break the limit, and for which child?
5. Now show the crossed columns. What is the least the second child must take, and how do you get it from what is left over?
6. As the second child takes one more, what happens to the third? Can a column that fits be followed by one where the third child is over the limit?
7. So how many columns fit, from the least to the most? Show the last stage of `one-row`.
8. What do you do for the other first shares? Show `count-rows`, then step through it.
9. What if the least comes out above the most? Show `no-room`, then step through it.
10. Few candies are left over. Could the least come out below zero? Could the most be more than what is left?
11. Suppose we limit only the first two children. Show `third-unchecked`, then step through it. Which limit breaks?

## Traps

- **Leaving the third child unchecked.** Ask: "Who makes sure the third child is within the limit?" Let them run `third-child-free`.
- **A least below zero.** Ask: "Can the second child take −1 candies?" Let them run `one-candy-tight`, which returns 4 instead of 3.
- **A most above what is left over.** Ask how many the second child can take when nothing is left. Let them run `one-candy-tight`.
- **Adding a row where no share works.** Ask what most − least + 1 gives when the least is 3 and the most is 1. Let them run `third-child-free`.
- **Forgetting the + 1.** Ask how many numbers there are from 2 to 3. Let them run `example-2`, which returns 6 instead of 10.

## Prerequisites

- A single loop that adds to a count.
- Counting the whole numbers from one value to another, both included.
