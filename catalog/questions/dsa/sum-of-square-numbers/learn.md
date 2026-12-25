## Pattern

Two pointers from opposite ends of the values that fit. Each total that misses throws one value away for good.

## Key insight

Pair the smallest value left with the largest one left. If the total is too small, the small value was already with its best partner, so it can go. If the total is too big, the large value was already with its smallest partner, so that one can go.

## Questions that lead there

1. Show `question`. What are we asked to do with the ten tiles? Could one of the two squares have no tiles?
2. For c = 18, which values of a and b are small enough to try? Why does 5 not fit?
3. How would you search with no cleverness at all? Show `every-pair`, then step through it.
4. For c near two billion, about 46,000 values fit. How many pairs is that?
5. Show `walk-in` at its start. Take the smallest value with the largest: 0 and 4. What is the total, and which way does it miss?
6. Pair that 0 with any smaller b. Can the total get bigger? So what can you say about its whole row?
7. If a total is too big, which value can go, and why?
8. Now step through `walk-in`. Before each step, say which of a and b will move.
9. How do we know when the answer is false? Show `no-pair`, then step through it.
10. How many totals can the walk need, at most?

## Traps

- **Checking only whether c is a square.** Ask: "Does one of the two have to be zero?" Let them run `sixty-five`.
- **Moving the wrong pointer.** Ask: "The total is too small. Would a smaller b help or hurt?" Let them run `five`.
- **Accepting a total that goes past c.** Ask: "Does a total above c prove anything?" Let them run `seven`.
- **Stopping when the pointers meet.** Ask: "Can a and b be the same number?" Let them run `two`.

## Prerequisites

- Squares and square roots of integers.
- A loop that moves two positions.
