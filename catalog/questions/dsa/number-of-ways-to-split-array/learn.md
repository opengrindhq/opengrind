## Pattern

Prefix sums: one pass that keeps the sum of the left part, and takes the right part from a total added up once.

## Key insight

Every cut splits the same numbers, so left plus right is always the total. Moving the cut one place moves one number from right to left. So each cut takes one addition and one subtraction.

## Questions that lead there

1. Show `question`. Where can you cut this list, and why is there no cut after the last number?
2. How would you test one cut with no cleverness at all? Show `both-sides`, then step through it.
3. Look at the grid. How many numbers does each cut add up? How many is that for 100,000 numbers?
4. Compare two neighbouring rows. Which numbers changed sides?
5. So how do you get the new left sum from the old one?
6. What do left and right add up to at every cut? If you know that number in advance, how do you find right?
7. Show `running-left`, then step through it. At each cut, which numbers does it read?
8. At the last cut of this example, both sides are 3. Does it count?
9. Once a cut is good, are all the later cuts good too? Show `good-then-bad`, then step through it.
10. Which kind of number caused that?

## Traps

- **Strict or not.** Ask what the statement says about equal sums. Let them run `equal-split-trap`.
- **Counting the last position.** Ask what is on the right after the last number. Let them run `pair-unequal`.
- **Stopping one cut short.** Ask which is the last real cut, and whether the loop reaches it. Let them run `zeros-pair`.
- **Counting everything after the first good cut.** Ask what a negative number does to the left sum. Let them run `example-4`.
- **Overflow in the sums.** In C++ or Java, ask how big the sums can get and which type holds them. With every sum in 32 bits, let them run `falling-big`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a sum up to date as you walk a list.
