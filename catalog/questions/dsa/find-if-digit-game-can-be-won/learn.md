## Pattern

Split the list into two groups in one pass, keep a total for each, and decide at the end.

## Key insight

Changing Alice's choice only swaps the two totals. She picks first, so she takes the larger one, and only a tie stops her.

## Questions that lead there

1. Show `question`. How many different choices does Alice have?
2. If she takes the one-digit numbers here, what does each side hold?
3. How could you answer with no cleverness at all? Show `both-games`, then step through it.
4. Compare the last totals of the two games. What changed between the games, and what didn't?
5. So how many totals do you really need to work out?
6. Show `two-groups`, then step through it. At the end, which group should Alice take?
7. Is there any list where neither choice wins? Let them build one before showing `tie`.
8. So what single comparison gives the answer?

## Traps

- **Counting 10 as a one-digit number.** Writing `x <= 10` puts 10 in the wrong group. Ask: "How many digits does 10 have?" Let them run `tie-by-one-pair`.
- **Only trying the one-digit group.** `singles > doubles` misses the wins where the two-digit group is larger. Let them run `only-doubles-win`.
- **Counting a tie as a win.** Returning true when the totals are level breaks the word "strictly". Let them run `example-3`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running total.
