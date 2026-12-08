## Pattern

Use an extra random source to build a bigger one, then throw away the outcomes that would make the shares uneven.

## Key insight

Two calls to a seven-way generator give forty-nine equally likely pairs. Forty of them split into four blocks of ten, so each final value gets the same share. The leftover nine are drawn again. Nothing is biased, because each kept pair is equally likely and each value owns the same number of kept pairs.

## Questions that lead there

1. How many equally likely outcomes do two calls to rand7 give you?
2. Can you split those outcomes evenly into ten groups? Why or why not?
3. What is the largest number of outcomes you can keep so that they do split evenly?
4. What should you do with the rest, and why is that still fair?
5. On average, how many calls to rand7 does each answer take?

## Traps

- **A cut-off one too low.** Keeping 1 to 39 gives 10 a smaller share than the others. Ask how many outcomes map to 10. Let them run `hundred-thousand-b`.
- **No cut-off at all.** Mapping all 49 outcomes with a remainder skews the answers. Let them run `hundred-thousand-a`.

## Prerequisites

- Probability of equally likely outcomes, and why uniform choices can be combined.
- Modular arithmetic, for mapping a range of numbers onto a smaller range.
