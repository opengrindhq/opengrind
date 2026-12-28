## Pattern

Add up a sum over all pairs one binary place at a time. In each place, two counts give the number of pairs that matter.

## Key insight

A pair adds a place's value only when one number has a 1 there and the other has a 0. So two products count those pairs: ones of the first array times zeros of the second, plus zeros of the first times ones of the second. No pair is ever visited.

## Questions that lead there

1. Show `question`. What is the XOR of 1 and 3, and in which place do they differ?
2. How would you get the total with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 100,000 numbers in each array?
4. Look at the finished grids. How much does one orange cell in the 4s grid add to the answer?
5. So what is the only thing you need to know about each grid?
6. Look at the 1s place alone. When does a pair differ there? Show `one-place` with its digits.
7. How many pairs take a 1 from the first array and a 0 from the second? Now show the first block.
8. Which pairs that differ are still missing? Show the second block.
9. What do you do with that count, and then what? Show `place-by-place`, then step through it.
10. How many places do numbers up to 10^9 need?
11. How big can the full sum get, and when should you take the remainder?

## Traps

- **Counting pairs where both have a 1.** That is AND. Ask which digits make an XOR digit of 1. Let them run `and-trap`.
- **Counting only one way round.** The 1 can come from either array. Ask what happens when all of the first array is 0. Let them run `single-large`.
- **Stopping before the highest place.** Ask which place is the highest that 10^9 fills. Let them run `single-large`.
- **Taking the remainder only at the end.** In C++ and Java the sum passes the 64-bit limit. Let them run `full-row`.

## Prerequisites

- Binary digits, and reading one of them with a shift and an AND with 1.
- What XOR of two numbers gives.
- Remainders: they can be taken after each addition.
