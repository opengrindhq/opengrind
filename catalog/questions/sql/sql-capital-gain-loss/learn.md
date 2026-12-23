## Pattern

A net for each group, where some rows add to it and others take away, and some groups have only one kind of row: one signed sum for each key.

## Key insight

A crate's net is its sold pounds minus its bought pounds. Two separate totals leave a blank when a crate has no moves of one kind, because a sum of nothing is NULL. Give each move its own sign instead, plus for sold and minus for bought, and add them once. Every crate has at least one move, so its sum is always a number.

## Questions that lead there

1. Six moves of three crates: which crate was never sold, and which was never bought? (picture: meet)
2. Work out CR-60's net by hand. Which move brings money in, and which pays it out? (picture: meet)
3. Group the moves by crate and add the pounds as they are. What does CR-60 show, and why is that too high? (picture: added)
4. Say we total sold and bought apart. What goes in the sold column for a bought move? (picture: two-totals)
5. What is CR-61's sold total when it has no sold pounds to add? Is it zero? (picture: two-totals)
6. What happens to a net when one side of the subtraction is NULL? Which crates lose theirs? (picture: two-totals)
7. Could each move carry its own direction, so that one sum is enough? What would a bought move add? (picture: signed)
8. Why can CR-61's sum not be NULL now? (picture: signed)
9. CR-61 made a loss. What should the report show, and what would a reader think if it showed zero? (picture: report)
10. CR-62's sum has a long tail of digits. Where does the rounding go, and how many times do we round? (picture: report)
11. If you had to keep two separate totals, what would you do with a missing one before subtracting? (picture: zeros)

## Traps

- **Ignoring the direction.** The query adds every move's pounds, so money paid out counts as money in. Ask: "Does a bought move raise or lower the crate's net?" Let them run `interleaved-trades`.
- **Subtracting a total that is missing.** Sold and bought are summed apart, and a crate with one kind of move gets a blank net. Ask: "What is the sold total of a crate that was only ever bought?" Let them run `only-buys-crates`, then `one-kind-crates`, which also has a crate that was only sold.
- **Cutting a loss to zero.** The net is right, but anything below zero is shown as zero. Ask: "How would your report show a crate that lost money?" Let them run `loss-crate`.

## Prerequisites

- Grouping rows and summing within each group.
- Choosing a value for each row with a condition.
- NULL: a sum skips it, a sum of nothing is NULL, and NULL in a subtraction makes the result NULL.
- Rounding a number to two decimals.
