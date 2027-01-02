## Pattern

OR over a run only ever grows. So before searching for the best run, ask how the value changes as the run gets longer.

## Key insight

Adding an element to a run can turn bits on, but never off. So stretching both runs to the full length never lowers the score.

## Questions that lead there

1. Show `question`. Pick any two runs of the same length. What is their score?
2. How would you find the best score with no cleverness at all? Once the length is fixed, do the two arrays affect each other? Show `every-length`, then step through it.
3. How many runs does an array of 100,000 numbers have?
4. Look at the score row at the end. What happens as the length grows?
5. Take one run and add the number next to it. Can its OR lose a 1?
6. Show `stretch`, the short pair only. What happens to each OR if both runs grow? Now show the full length.
7. So which two runs do you need to measure? Do they always have the same length?
8. What is left to compute? Show `whole-arrays`, then step through it.
9. In step 3, one number changes nothing. Does that break the argument?

## Traps

- **Adding the largest number of each array.** Ask: "Can the OR of two numbers be bigger than both?" Let them run `single-max-trap`.
- **Putting both arrays into one OR.** A bit that both arrays have must count twice. Let them run `equal-run`.
- **Adding the numbers of a run instead of ORing them.** A repeated number adds nothing to an OR. Let them run `repeats`.
- **Measuring every run.** It is correct but quadratic. Let them run `random-row`.

## Prerequisites

- Binary numbers and bitwise OR.
- A single pass over an array.
