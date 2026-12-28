## Pattern

Binary search on the answer, then a greedy fill from the left. The answer searched for is the number of copies.

## Key insight

For a fixed number of copies, each copy must hold every letter's count divided by the copies, rounded up. More copies never make that share bigger, so one try rules out every count on one side.

## Questions that lead there

1. Show `question`. Which matters first, fewer copies or a smaller string?
2. Suppose we use two copies, and `t` is needed three times. How many `t`'s must one copy hold? Why not one and a half?
3. How do you tell whether that many copies is enough? Show `one-more-copy`, then step through it.
4. When is there no answer, however many copies we use?
5. Look at the rows again. Can a row get longer when we add a copy?
6. So if five copies are enough, what do you know about six? If two are too few, what about one? Show `rule-out`, then step through it.
7. We have the number of copies. Which letters must be in the segment, and which slots are free?
8. What should go in a free slot, and where? Show `fill-slots`, then step through it.
9. Why can the first `c` go in only once the spare slot is used?

## Traps

- **Putting the spare slots at the end.** Ask which string comes first, "mmmaa" or "aammm". Let them run `pad-at-end-trap`.
- **Rounding the share down.** Ask how many of a letter all the copies hold together, and whether that reaches the count. Let them run `example-4`.
- **Skipping the check for no answer.** Ask how many slots three different letters need, with a thousand copies. Let them run `example-3`.

## Prerequisites

- Counting letters with an array or a map.
- Binary search for the first value that works.
- Comparing two strings of the same length in dictionary order.
