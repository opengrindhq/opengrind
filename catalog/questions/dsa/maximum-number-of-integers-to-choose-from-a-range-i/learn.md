## Pattern

Greedy choice on numbers already in order: pick the lowest allowed number each time, and stop at the first one that does not fit. A hash set answers "is it banned?".

## Key insight

The k lowest allowed numbers have the smallest total of any k allowed numbers. If even they pass `max_sum`, no group of k fits.

## Questions that lead there

1. Show `question`. Does picking 6 add more to the count than picking 1?
2. What if you pick from the top down? Show `largest-first`, then step through it. Where did the cells go?
3. If you could pick only one number, which one leaves the most room? What about two numbers?
4. Show `lowest-first`, then step through it. What does a banned number do to the walk?
5. At the last step, 6 does not fit. If `n` were 7, could 7 fit?
6. Three numbers are picked. Why can no group of four fit?
7. How does the code know that a number is banned? Show `list-check`, then step through it. How many comparisons does one number need?
8. How many is that for 10,000 numbers and 10,000 banned entries?
9. What could answer "is x banned?" without searching the list? Show `set-check`, then step through it. What changed, and what stayed the same?

## Traps

- **Picking the largest numbers first.** Ask: "What does one large number leave room for?" Let them run `largest-first-trap`.
- **Stopping at a banned number.** Ask: "Does a banned number end the walk, or only remove itself?" Let them run `gap-trap`.
- **Turning away an exact fit.** Ask: "Is a total equal to `max_sum` allowed?" Let them run `exact-fit`.
- **Walking past n.** Ask: "What ends the walk when `max_sum` is huge?" Let them run `example-3`.

## Prerequisites

- A loop with a running total.
- Hash sets, for asking whether a value is there.
- Saying why a greedy step is safe, at least informally.
