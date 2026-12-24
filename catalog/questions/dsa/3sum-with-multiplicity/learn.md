## Pattern

Count the copies of each value, then go over choices of values instead of positions.

## Key insight

Equal values can stand in for each other, so only the number of copies matters. Three chosen values give a product of copies, and a value used twice or three times gives pairs or threes of its copies.

## Questions that lead there

1. Show `question`. Are two triples with the same values but different positions one triple or two?
2. How would you count with no cleverness at all? Show `every-triple`, then step through it.
3. How many index triples is that for 3,000 numbers?
4. Look at the green cells of `every-triple`. What do all the hits have in common?
5. If you know there are two 0s and three 4s, do you still need their positions?
6. With 2 copies of one value, 3 of another and 5 of a third, how many index triples take one of each?
7. Now one value is used twice. Is it still a plain product? Show `equal-pair`, then step through it.
8. And when all three values are equal? Show `equal-three`, then step through it.
9. How many different values can appear? Once `a` and `b` are chosen, what is left to choose?
10. How do you make sure 0, 0, 4 and 0, 4, 0 are not both counted? Show `by-value`, then step through it.

## Traps

- **Multiplying the copies when values are equal.** Ask: "Can one position be used twice? Is positions 1 and 3 a different pair from 3 and 1?" Let them run `equal-values-trap`.
- **Pairing the wrong value.** The equal two may be the larger ones. Ask: "With 1, 5, 5, 5, 9, how many ways make 11?" Let them run `low-then-pair`.
- **Forgetting the remainder.** Ask how big the count gets when all 3,000 values are 100. Let them run `hundred-all`.

## Prerequisites

- Counting how often something appears, with an array or a map.
- Multiplying independent choices.
- Nested loops that go in rising order, so each choice comes up once.
