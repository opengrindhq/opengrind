## Pattern

Enumerate the candidates: when the numbers you want are rare and easy to build, build them instead of searching the range for them.

## Key insight

Every ideal number is one power of 3 times one power of 5. Powers grow so fast that fewer than 150 such products fit under a billion, so you can write them all out and count those in the range.

## Questions that lead there

1. Show `question`. Why does 45 count, and why doesn't 30?
2. How would you test one number? Show `check-each`, then step through it.
3. What is left of 30 at the end, and what does that tell you?
4. How many numbers would you test if the range ran from 1 to a billion?
5. How would you build an ideal number, instead of looking for one?
6. How many powers of 3 are there up to a billion? Let them guess, then work it out.
7. Show `products` at its start. Which box does 45 go in? Could it go in any other?
8. Step through `products`. When a value is below `low`, should the row stop? What about a value over `high`?
9. When can you stop adding rows?

## Traps

- **Leaving out the low end.** Ask whether both ends are in the range. Let them run `single-hit`.
- **Counting every multiple of 3 or 5.** Ask what else 30 is built from. Let them run `example-4`.
- **Forgetting 1.** Ask what you get with no 3s and no 5s. Let them run `single-one`.
- **Stopping a row at a value below the range.** Ask what comes after 5 in the first row. Let them run `example-1`.
- **A 32-bit product in C++ or Java.** Ask how big the value is just after the last multiplication. Let them run `limit-top`.

## Prerequisites

- Loops inside loops.
- Powers, and dividing out a factor with the remainder operator.
