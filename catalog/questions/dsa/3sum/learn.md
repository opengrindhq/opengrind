## Pattern

Sort the list, fix one value, then solve a two-value problem on the rest with two pointers.

## Key insight

Once the list is sorted, one sum tells you which pointer to move: too small means the left value must grow, too large means the right value must shrink. Repeated values are the only trap, since each set must be reported once.

## Questions that lead there

1. Count the triples the nested loops check for 3000 values. Is that the cost you can afford?
2. In sorted order, what does a sum that is too small tell you about the left value?
3. For a fixed value, which values can still be part of an answer after you find one?
4. When you record a set, which repeats must you pass over before continuing?
5. If the answer for one fixed value might have several sets, what does stopping early cost you?

## Traps

- **Forgetting to skip repeats.** Ask: "What is reported when the list has three equal negatives and three equal positives?" Let them run `repeat-values-trap`.
- **Stopping after the first set.** Ask: "Can one fixed value start more than one set?" Let them run `one-per-start-trap`.
- **An empty answer.** Ask what should be returned when nothing sums to zero. Let them run `no-answer-small`.

## Prerequisites

- Sorting a list, and what order does for comparisons.
- Two pointers moving inward from opposite ends.
- Writing a loop that skips repeated values.
