## Pattern

A lazy update: record a change to the whole row in one value, and apply it only when a bit is read. Beside it, a running count.

## Key insight

After a flip, the old row still holds all the information. It only has to be read the other way round, so one value, `inverted`, can stand for the whole flip. The number of ones needs no recount either: a flip turns it into `size - ones`, and a fix or unfix moves it by one, or not at all.

## Questions that lead there

1. Show `question`. What do the bits look like just before the flip, and just after?
2. What is the plainest way to write the class? Show `rewrite-all`, then step to the first flip. How many bits did that one call write?
3. Step on to `count`, `to_string` and the last call, `all`. How many bits does each read? Which of the three can't avoid it?
4. With 100,000 bits and 100,000 calls, how much work could that be?
5. Look at a row before and after a flip. If you kept only the old row, could you still say what each bit is now?
6. So what is the least you must write down when a flip happens?
7. Show `two-readings`, then step to the first flip. What moved, and which stored bits changed?
8. Without looking at the row, how can you get the new number of ones from the old one?
9. Step to `fix(0)`. Why does nothing change?
10. Before you step to the `fix(1)` that comes after `fix(0)`: the real bit must become 1. What must be stored?
11. Step through `unfix(4)`, `count` and the last flip. Which of these calls depends on how long the row is?
12. What if `fix` skipped the check and always added one? Show `counted-twice`, then step through it. Which answers go wrong?
13. What does each call cost now?

## Traps

- **Counting a repeated fix.** The bit was already 1, so nothing was gained. Ask: "How many bits are set now?" Let them run `repeat-fix`.
- **Taking one away on every unfix.** The same mistake in the other direction, on a bit that is already 0. Let them run `example-2`.
- **Storing the plain value after a flip.** A fix that stores 1 after an odd number of flips leaves a bit that reads as 0. Let them run `fix-after-flip`.
- **Checking the stored bit, not the real one.** After a flip, the two are opposite, so a fix that is needed gets skipped. Let them run `fix-after-flip`.
- **Flipping without correcting the count.** Ask what the old zeros are now. Let them run `fill-then-flip`.
- **Joining the stored bits in to_string.** It must swap each one while the flag says the row is swapped. Let them run `all-zeros`.

## Prerequisites

- Writing a class with several methods that share its fields.
- XOR on single bits: `b ^ 0` is `b`, and `b ^ 1` is its opposite.
- What O(1) per call means.
