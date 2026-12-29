## Pattern

Finding the best result over all ranges by carrying a small set of results from one end position to the next. It works for AND because a longer range never gains a bit.

## Key insight

Making a range longer never turns a bit back on. So the ranges that end at one position give at most 21 different ANDs for 20-bit numbers. The next position's ANDs come from those values, plus the new number alone.

## Questions that lead there

1. Show `question`. What is the AND of the 14 and the 12? How far is that from the target?
2. How would you find the closest range with no cleverness at all? Show `every-range`, then step through it.
3. How many ranges does a list of 100,000 numbers have? Go up one column of our small grid: what do the values do?
4. Take only the ranges that end at the last number. Show `last-column` up to the ranges. Make a range longer: can a bit go from 0 back to 1?
5. So how many different ANDs can the ranges ending at one position have? Now show the bits that turn off.
6. A new number arrives. Which ranges end at it? How does each one relate to a range that ended just before?
7. Two of those ranges have the same AND. Do we need to remember both?
8. What do you keep from one number to the next, and when do you measure it? Show `carry-values`, then step through it.

## Traps

- **Forgetting the new number alone.** Ask: "Which range has only this number in it?" Let them run `lone-value-wins`.
- **Only the ranges that start at the first number.** Ask: "Which starting points does your loop ever use?" Let them run `climbing`.
- **Measuring only after the last number.** Ask: "What about a range that ends in the middle?" Let them run `falling-set`.
- **Starting the best distance at 0.** No range can beat 0, so it is returned every time. Let them run `example-1`.
- **Stopping as soon as the AND falls below the target, before measuring it.** That first value below may be the closest of all. Let them run `bits-run`.
- **Keeping one entry for every range instead of every different value.** The answer is still right, but the work is quadratic again. Ask what a second copy of the same AND could ever add.

## Prerequisites

- Bitwise AND, and reading a small number in binary.
- Sets, which hold each value once.
- Absolute difference as a distance between two numbers.
