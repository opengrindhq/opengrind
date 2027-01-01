## Pattern

Binary search on the answer: guess a count, check it in one pass, and let each check rule out a whole side.

## Key insight

If `p` survives a count of deletions, it survives every smaller count, because putting letters back can't break a match. If it fails at a count, it fails at every larger one.

## Questions that lead there

1. Show `question`. The first listed index is 1. Does deleting that one letter stop `p` from being found?
2. So can you judge a listed index by itself, or do you have to look for `p` again?
3. How would you check one count? Show `one-check`, then step through the first row.
4. When two copies of the needed letter remain, which one do you take, and why is that safe?
5. Now find the largest count with no cleverness at all. Show `each-count`, then step through it.
6. How many checks is that when the list has 100,000 indices?
7. Count 4 fails. What can you say about counts 5, 6 and 7 without checking them?
8. Count 2 works. What can you say about counts 0 and 1?
9. So which count should you check first? Show `halve-counts`, then step through it.
10. When a count works, why does `low` stay on it, while `high` moves below a count that fails?

## Traps

- **Starting high one short.** Ask: "Could every listed index go?" Let them run `full-removal-trap`.
- **Rounding mid down.** With low and high side by side, mid is low again and the loop never ends. Let them run `nothing-removable`, or step it by hand.
- **Holding on to the first match.** One deleted letter of that match need not end it, because p may be found elsewhere. Let them run `last-letter-back`.
- **Deleting the first mid letters of s.** The list holds the indices to delete, in its own order. Let them run `example-1`.

## Prerequisites

- Checking whether one string is a subsequence of another in a single pass.
- Halving a range of numbers with two ends and a middle.
