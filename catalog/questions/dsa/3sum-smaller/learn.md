## Pattern

Sort the values, fix one value, then close in from both ends of the rest, counting whole stretches at once.

## Key insight

After sorting, a sum below the target at the two pointers tells you more than one thing. Every position between the left pointer and the right pointer, used as the right value, also gives a sum below the target. So the whole gap is counted in one step.

## Questions that lead there

1. How many triples are there in a list of 3,500 values? Is checking each one practical?
2. Does sorting change the count? Why or why not?
3. Fix the first value. What is left to decide about the other two?
4. Suppose the sum at the two pointers is below the target. What happens if you move the right pointer inward instead?
5. If the left value is fixed and the sum is below the target, how many right positions work?

## Traps

- Counting one triple per step. Ask: "When the sum is below the target, how many right positions could pair with this left?" Let them run `edge-target-at-floor`.
- Counting a sum that equals the target. Ask: "Is a sum equal to the target below the target?" Let them run `edge-all-equal-no-count`.
- Forgetting that the count can be large. Ask: "What is the largest possible count for 3,500 values?" Let them run `large-all-zeros`.

## Prerequisites

- Sorting an array and reading it with two indices.
- Saying why a step that drops a candidate is safe.
