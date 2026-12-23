## Pattern

Rejection sampling: build a bigger set of equally likely outcomes, keep a part that splits evenly, and draw again for the rest.

## Key insight

Two calls to `rand7` give 49 equally likely numbers. The first 40 make four full rows of ten, so each answer owns exactly four of them. The numbers 41 to 49 make a short row, so they are refused and both draws are made again.

## Questions that lead there

1. Show `question`. Can one call to `rand7` give ten equally likely answers? Why not?
2. How many different pairs do two calls make, and is any pair more likely than another?
3. How could you give every pair its own number from 1 to 49? What goes wrong if you add the two draws?
4. Show `shares` up to the 49 pairs. Which answer does each number give?
5. Which answer gets fewer numbers than the others? Now show the short column.
6. What is the largest amount of numbers you can keep so that every answer gets the same count? Show the row left out.
7. What do you do when a pair lands on that row? Show `draw`, then step through it.
8. Why is it still fair after a refused pair?
9. On average, how many calls to `rand7` does one answer take?

## Traps

- **A cut-off one too low.** With `x < 40`, answer 10 owns three numbers and the others four. Ask how many numbers give 10. Let them run `hundred-thousand-b`.
- **No cut-off at all.** A remainder over all 49 numbers gives 10 four numbers and the others five. Let them run `hundred-thousand-a`.
- **Adding the two draws.** Ask how many pairs add up to 2, and how many add up to 8.
- **Drawing only one number again.** After a refusal, the first draw was 6 or 7. Ask what is still equally likely if it stays.

## Prerequisites

- Equally likely outcomes, and how two independent choices combine.
- The remainder operator, for turning a large range into a small one.
