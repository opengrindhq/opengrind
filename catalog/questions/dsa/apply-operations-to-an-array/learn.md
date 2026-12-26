## Pattern

A simulation: do the steps in the order the statement gives, then move the zeros in one separate pass.

## Key insight

A step can change only the pair it looks at, and the next step sees that change. So one pass from left to right does all the steps. After that, a nonzero value's final place is the number of nonzero values before it, so one more pass moves every zero.

## Questions that lead there

1. Show `question`. Which places does step `i` look at, and which of them can the step before have changed?
2. What should a step do when one of its two values is a zero? What if both are? Show `merge`, then step through it.
3. After step `i`, can place `i` ever change again? Can a doubled value double twice?
4. How many steps does a list of `n` values take? Is there anything to save there?
5. Suppose each zero swaps with its right neighbour until it reaches the end. How many swaps is that when 1,000 zeros stand in front of 1,000 other values?
6. Take one nonzero value. How many values end up in front of it? Show `gather`, then step through it.
7. At the end of that picture two 8s are neighbours. Why don't they merge?
8. What if each pair were compared in `nums` instead of the changed copy? Show `input-pairs`, then step through it.
9. What if the zeros moved before the steps? Show `zeros-out`, then step through it.

## Traps

- **Comparing pairs in the input.** Ask: "After the first step, what does the second step see?" Let them run `original-values-trap`.
- **Moving the zeros first.** Ask: "Take a zero out. Which values are neighbours now?" Let them run `zeros-first-trap`.
- **Merging again after the zeros move.** Ask when the steps are over. Let them run `no-cascade`.
- **Forgetting the zeros at the end.** Ask: "How many values must the answer have?" Let them run `two-zeros`.

## Prerequisites

- Walking a list with an index.
- Changing a list while going through it.
