## Pattern

Binary search on the slope: compare the middle with the value after it, and keep the side that holds the peak.

## Key insight

Before the peak, the next value is always higher. From the peak on, it is always lower. So one look at a pair of neighbours says which side of the peak you are on, and everything on the wrong side goes at once.

## Questions that lead there

1. Show `question`. What makes 5 the peak? What does the list do before it, and after it?
2. How would you check one position against the definition? Show `test-each`, then step through it.
3. Which values does each test read again? How could one walk avoid that?
4. Show `scan`, then step through it. Why can we stop at the first fall and not look further?
5. How many looks does the walk need when the peak is near the end of 100,000 values? What does the question ask for?
6. Show `two-sides` up to the orange values. Pick any position. What does the next value tell you?
7. If the next value is higher, which positions can't be the peak? Now show the one look.
8. If the next value is lower, which positions can't be the peak? Can the middle itself be the peak?
9. Which position should you look at first? Show `halve`, then step through it.
10. When one cell is left, how do you know it is the peak?

## Traps

- **Dropping the middle on a fall.** Ask whether the middle could be the peak. Let them run `descent-trap`, then show drop-trap and step through it.
- **Moving lo onto the middle after a climb.** With two cells left, the middle is lo, so nothing moves and the loop never ends. Let them run `example-1`.
- **Searching only the middle of the list.** Ask whether the peak can sit next to an end. Let them run `near-edge-long`.
- **Returning the value.** The question asks for the position. Let them run `example-2`.

## Prerequisites

- Binary search on a sorted list, keeping the two ends right as the range shrinks.
- Reading two neighbouring values as a climb or a fall.
