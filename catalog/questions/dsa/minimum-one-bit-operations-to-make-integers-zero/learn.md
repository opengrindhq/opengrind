## Pattern

XOR of every right shift. Each 1 in the number turns over its own bit of the answer and every bit to its right.

## Key insight

The moves join all numbers into one road that ends at 0. The road from a top bit is a mirror: the lower bits go out, the top bit flips, and they come back the same way. So the moves for a number are the length of the road minus the moves for the number without its top 1.

## Questions that lead there

1. Show `question`. Which bits may flip now, and why not the middle one?
2. How many different moves does any number have? What about 0?
3. How would you find the fewest moves with no cleverness at all? Show `search`, then step through it.
4. What shape does the blue make? How much of it leads away from 0?
5. If all numbers lie on one road, what is the answer for a number?
6. Show `fold` with the whole road. How long is it, and how do you know without counting moves?
7. What must the last two bits be before the first bit can flip? Show the turn. What do the last two bits do after it?
8. How far along the road is 110? Show where six stands. How many moves are left?
9. Write 7 − 3 in binary. What did the subtraction do to each bit?
10. So what does each 1 in the number do to the answer? Show `slide`, then follow one colour through it.
11. When may the loop stop?

## Traps

- **Stopping after one shift.** Ask: "Which bits must the 1 in 100 turn over? Which did it reach?" Let them run `four-trap`: one shift gives 6, and the answer is 7.
- **Looking only at the top 1.** The length of the whole road is not the answer when lower bits are on. Let them run `example-1`: it gives 7, and the answer is 6.
- **Adding the road lengths of all the 1s.** A lower 1 means the number is already part of the way along, so it takes moves off. Let them run `example-4`: adding gives 10, and the answer is 4.
- **Searching for large numbers.** The search is right but visits over a billion numbers. Let them run `billion`.

## Prerequisites

- Binary numbers, right shift and XOR.
- Breadth-first search, for the first approach.
