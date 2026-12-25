## Pattern

Counting the different results over all runs by carrying a small set of results from one end position to the next. It works for OR because a longer run never loses a bit.

## Key insight

Making a run longer never turns a bit off. So the runs that end at one position give at most 31 different ORs for 30-bit numbers. The next position's ORs come from those values, plus the new number alone.

## Questions that lead there

1. Show `question`. What is the OR of the first two numbers? And of the whole list?
2. How would you count the different ORs with no cleverness at all? Show `every-run`, then step through it.
3. How many runs does a list of 50,000 numbers have? How many cells of our small grid found nothing new?
4. Take only the runs that end at the last number. Show `last-column` up to the runs. Make a run longer: can a bit go from 1 back to 0?
5. So how many different ORs can the runs ending at one position have? Now show the bits that turn on.
6. A new number arrives. Which runs end at it? How does each one relate to a run that ended just before?
7. Two of those runs have the same OR. Do we need to remember both?
8. What do you keep from one number to the next, and what do you keep for the whole list? Show `carry-values`, then step through it.

## Traps

- **Only the runs that start at the first element.** Ask: "Which starting points does your loop ever use?" Let them run `carry-trap`.
- **Returning the size of the last set.** Ask: "Where did the values from earlier positions go?" Let them run `bits-spread`.
- **Adding up the sizes of the small sets.** The same value can turn up at two positions. Let them run `example-3`.
- **Keeping one entry for every run instead of every different value.** The answer is still right, but the work is quadratic again. Ask what a second copy of the same OR could ever add.

## Prerequisites

- Bitwise OR, and reading a small number in binary.
- Sets, which hold each value once.
- Nested loops over the starts and ends of runs.
