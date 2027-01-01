## Pattern

Sort, then read the answer off two neighbouring values. This works when a question only asks how many values fall on each side of a cut.

## Key insight

The values below any `X` are always the smallest ones. So `X` must be above the `b`-th smallest value and at most the next one, and the difference between those two is the answer.

## Questions that lead there

1. Show `question`. Does `X` have to be one of the values in the list?
2. Take `[9, 2, 7, 3, 1]` with `a = 2` and `b = 3`. Is 5 a valid `X`? How did you check?
3. Which `X` would you try if you had to try them all? Why not 0, and why not 10?
4. Show `every-cutoff`, then step through it. What do you notice about where the valid ones are?
5. How much work is that if one value is a billion?
6. Exactly three values must be below `X`. Which three can they be? Could 7 be below `X` while 3 is not?
7. So which of those three is the hardest to get below `X`? Show `two-values`, up to `lower`.
8. Which value stops `X` from going higher? May `X` be equal to it? Show the step for `upper`.
9. How many integers are left? Say the sum before you show the last step.

## Traps

- **Reading positions b - 1 and b without sorting.** Ask which value has to be the one below `X`, and where it sits. Let them run `unsorted-trap`.
- **Counting only the numbers strictly between the two values.** Ask on which side 3 falls when X is 3. Let them run `three-in-a-row`.
- **Mixing up the two counts.** From smallest to largest, the values that go below X come first, so b gives the position, not a. Let them run `example-1`.
- **Sorting numbers as text in JavaScript.** A plain sort puts 100 before 3. Let them run `example-2`.
- **Trying every X.** It is correct but far too slow when the values are large. Let them run `huge-gap`.

## Prerequisites

- Sorting a list, and what a sort costs.
- Reading a value by its position, counted from 0.
