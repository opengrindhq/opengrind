## Pattern

Binary search on the answer: try a value, check whether it works, and rule out every value on one side of it.

## Key insight

If a speed fits, every faster speed fits too. So the speeds split once, into too slow and fast enough, and one try in the middle settles a whole side.

## Questions that lead there

1. Show `question`. How long does a heap of 10 take at speed 4? What happens in the last hour?
2. There are 20 bananas and 4 hours. Is 5 an hour enough? Show `one-speed`, then step through it.
3. With no cleverness at all, how would you find the smallest speed that fits? Show `try-each`, then step through it.
4. How many tries could that take when a heap holds a billion?
5. Raise the speed by one. Can any heap take longer than before?
6. So what do the hours look like across all the speeds? Show `one-block`, one stage at a time.
7. You try one speed and it fits. Which speeds are settled? What if it is too slow?
8. What is the smallest speed worth trying, and the largest? Why does the largest always fit?
9. Which speed should you try first? Show `halve-speeds`, then step through it.
10. When `mid` fits, why does `high` move onto `mid` and not below it?

## Traps

- **Sharing the bananas evenly.** Ask: "What happens to the rest of the hour when a heap runs out?" Let them run `averaging-trap`.
- **Rounding the hours down.** Ask: "Does a heap of 5 finish in one hour at speed 3?" Let them run `rounding-trap`.
- **Starting high too low.** Ask whether the answer can be the biggest heap itself. Let them run `value-limits-pair`.
- **Moving high below a mid that fits.** Ask what happens if mid was the answer. Let them run `example-4`, where the third try, speed 7, is the answer.

## Prerequisites

- Integer division, and rounding up with it.
- Binary search on a sorted list.
