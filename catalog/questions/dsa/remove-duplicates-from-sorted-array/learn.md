## Pattern

One pass over a sorted list, keeping each value that differs from the last one kept. It is a form of two pointers: one position reads, the other marks the end of the result.

## Key insight

The list is sorted, so the last value kept is the biggest one kept. The next value either equals it, and is a repeat, or is bigger than everything kept, and is new. One comparison is enough.

## Questions that lead there

1. Show `question`. What should come back for this list?
2. How would you tell a new value from a repeat, with no cleverness at all? Show `check-all`, then step through it.
3. Look at the columns of the grid. What happens to them as more values are kept?
4. The list is sorted. Where can the copies of one value be?
5. Which of the values kept is the biggest?
6. Can the next value be smaller than that one? What if it is equal? What if it is bigger?
7. So how many comparisons does one value need? Show `last-only`, then step through it.
8. What should the first value do, when nothing is kept yet?
9. What goes wrong if you compare each value with the one before it in the input? Show `wrapped`, then step through it.

## Traps

- **Looking before the first value.** Ask: "What does index minus one point to on the first value?" Let them run `all-equal`.
- **Starting with a placeholder.** Ask: "If you start with zero as the last kept value, what happens to a leading zero?" Let them run `zeros`.
- **Comparing with the next value.** Keeping a value when it differs from the next one works until the last value, which has no next. Ask what happens there. Let them run `ends-repeat`.

## Prerequisites

- Lists and one pass over them.
- Reading the last item of a list, and checking first that the list isn't empty.
