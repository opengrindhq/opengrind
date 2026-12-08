## Pattern

Two pointers at opposite ends of a sorted array, where each step settles one answer, placed from the outside in.

## Key insight

Squaring makes the largest values sit at the two ends, since the numbers grow in size toward both ends. So the largest square is always one of two candidates, and the answer can be filled from its largest position backwards.

## Questions that lead there

1. What does squaring do to a negative number?
2. Which squares could be the largest of all?
3. Where in the input are the numbers with the largest squares?
4. If you know the largest square, where should it go in the answer?
5. After placing it, what is left to decide?

## Traps

- **Filling from the front with the smaller end.** Ask which square should go at the back of the answer. Let them run `smaller-end-trap`.
- **Squaring without sorting the result.** Ask whether the squares stay in order after squaring. Let them run `sort-trap`.
- **Forgetting zero.** Check the array with a zero in the middle. Let them run `zeros-mixed`.

## Prerequisites

- Arrays and indexes.
- Multiplication of negative numbers.
