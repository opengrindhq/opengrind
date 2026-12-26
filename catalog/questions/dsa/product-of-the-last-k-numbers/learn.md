## Pattern

Prefix products: store a running result after every number, so any window comes from two stored results.

## Key insight

The product of everything so far is the window times what came before it. Both were stored, `k` numbers apart, so one division gives the window. A zero can't be divided out, so the list starts again at each zero.

## Questions that lead there

1. Show `question`. When a query comes, which numbers does it ask about?
2. How would you answer one query with no cleverness at all? Show `every-window`, then step through it.
3. How much work could that be with 20,000 numbers and 20,000 queries?
4. The stream is 2, 3, 4. Its whole product is 24. How could you get the last two from 24, without multiplying them?
5. Where would you have seen the number you divided by? What should each `add` keep?
6. What should the list hold before any number comes, so that a window covering everything still works?
7. Show `divide-out` and step up to the first query. What do blue and orange stand for?
8. Now a zero arrives. If you kept multiplying, what would every later product be? Could you still divide?
9. So what should happen to the list at a zero? Step `divide-out` through the zero.
10. A window reaches back to that zero. How can you tell from the list alone? Step to the last query.

## Traps

- **No restart at a zero.** Ask what every product after a zero is, and what 0 divided by 0 gives. Let them run `zero-reset-trap`.
- **No check that the window holds the zero.** Ask what sits k places back when fewer than k numbers came since the zero. Let them run `zero-then-window`.
- **The length check off by one.** The list has one more entry than it has numbers, so a query for as many numbers as it has entries already reaches the zero. Let them run `zero-just-added`.
- **Dividing by the entry just after the right one.** Ask which window number that entry already holds. Let them run `whole-stream-window`.

## Prerequisites

- Running totals, and how the difference of two totals gives a range.
- Why the division is exact: the newest product is the window's product times an integer.
