## Pattern

Two pointers from opposite ends of a sorted list, where each fitting pair counts a whole power of two of subsequences at once.

## Key insight

Only the smallest and the largest number matter. When the two ends of the sorted list fit, keep the left one: every later number up to the right end is free to be in or out. That is 2 to the power (right − left) good subsequences from one sum.

## Questions that lead there

1. Show `question`. Which two numbers of a group decide whether it is good?
2. How would you count the good groups with no cleverness at all? Show `every-group`, then step through it.
3. In the last step, what did the number between the ends change?
4. How many groups would 30 numbers make?
5. Does the order of the list matter for a smallest or a largest? What could you do to the list first?
6. Fix a smallest and a largest number. How many groups have exactly those two ends? Show `every-ends`, then step through it.
7. Add up the filled cells in the first row. What number do you get, and why?
8. The smallest and the largest number left don't fit together. Which of them can never be in a good group?
9. They do fit. What can you count at once, and which number is finished? Show `close-in`, then step through it.
10. What happens when both markers stand on the same number?

## Traps

- **Skipping the sort.** Ask: "Could a bigger number hide between your two ends?" Let them run `unsorted-trap`.
- **Counting only groups that use both ends.** The right number is free too, so the power is right − left, not one less. Let them run `two-small`.
- **Returning the count without reducing it.** Ask how large the count can get. Let them run `all-ones-large`.

## Prerequisites

- Sorting a list.
- Counting in-or-out choices: k numbers give 2 to the power k.
- Taking a remainder as a sum grows.
