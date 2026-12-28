## Pattern

Checking a topological order: turn a sequence into a position for each item, then test every dependency with one comparison.

## Key insight

"Does `a` come before `b`?" is slow to answer by searching, and instant once each item's position is known. One pass over the sequence writes all the positions. The same pass shows whether an item repeats, and with exactly `n` entries, no repeat means no item is missing.

## Questions that lead there

1. Show `question`. Which of the four rows is not a valid order, and which arrow does it break?
2. Three rows are valid. So could we work out one correct order and compare each row with it?
3. Take one dependency and one very long row. How would you check it by hand?
4. Do that for 100,000 dependencies. What work are you repeating?
5. What could you write down during one pass over the row, so that you never search it again?
6. Before any dependency, what must a row have to count as an order of all the items? Can the same pass check that?
7. Show `positions`, then step through it. Why is row 0 rejected without being read? At the repeat, ask what must be true of some other item.
8. Now take a dependency from `a` to `b`. Which two numbers do you look up, and what must be true of them?
9. Show `compare`, then step through it. Before each step, ask which way the arrow will point.
10. What do the two positions look like for the dependency `[1, 1]`? What should the answer be?
11. What if we skip a dependency whose item isn't in the row? Show `skipped`, then step through it.
12. Do we need to look for cycles?

## Traps

- **Skipping dependencies on items that aren't there.** Ask: "Item 2 never appears. Which comparison notices?" Let them run `missing-item`.
- **Checking the length but not repeats.** Ask: "Three entries for three items. Must all three items be there?" Let them run `repeated-item`.
- **Rejecting only when the first position is greater.** Ask: "An item must come before itself. What are its two positions?" Let them run `self-loop`.
- **Comparing with one order you built yourself.** Ask: "Is there only one valid order?" Let them run `example-1`.
- **Checking only entries that are next to each other.** Ask: "Item 2 must come before item 0, and item 1 sits between them. Would you see it?" Let them run `last-before-first`.
- **Searching the row for each dependency.** Ask: "How many entries do you read for one dependency? And for all of them?" Let them run `chain-swapped`.

## Prerequisites

- Arrays, and using a value as an index.
- Reading a pair `[a, b]` as an arrow from `a` to `b`.
