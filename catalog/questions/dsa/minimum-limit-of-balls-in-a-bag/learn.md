## Pattern

Binary search on the answer: try a limit, check whether it works, and rule out every limit on one side of it.

## Key insight

A bigger limit never needs more splits. So the limits divide once, into those that need too many splits and those that work. One count in the middle settles a whole side.

## Questions that lead there

1. Show `question`. Which bag would you split first, and where would you cut it?
2. One bag of 12 has 5 splits. What do you get by halving the largest bag each time? Is that the best?
3. Suppose no bag may hold more than 4 balls. How few new bags can a bag of 10 become? How many splits is that? Show `one-bag`, then step through it.
4. What changes when the limit is 5 and the bag divides evenly?
5. With no cleverness at all, how would you find the smallest limit that fits the budget? Show `try-each`, then step through it.
6. How many limits could that try when a bag holds a billion balls?
7. Raise the limit by one. Can any bag need more splits than before?
8. So what do the splits look like across all the limits? Show `one-block`, one stage at a time.
9. You count one limit and it works. Which limits are settled? What if it needs too many splits?
10. What is the smallest limit worth trying, and the largest? Why does the largest always work?
11. Which limit should you try first? Show `halve-limits`, then step through it.
12. When `mid` works, why does `high` move onto `mid` and not below it?

## Traps

- **Halving the largest bag.** Ask: "Where should the first cut go if you want six equal bags?" Let them run `example-3`.
- **Counting one split too many.** Ask: "How many splits turn a bag of 6 into two bags of 3?" Let them run `six-once-trap`.
- **Starting high too low.** Ask whether the answer can be the largest bag itself. Let them run `even-group`.
- **Moving high below a mid that works.** Ask what happens if mid was the answer. Let them run `example-2`, where the first limit tried is the answer.

## Prerequisites

- Integer division, and what it does with a remainder.
- Binary search on a sorted list.
