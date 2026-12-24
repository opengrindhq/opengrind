## Pattern

An in-order walk of a search tree, counting runs of equal values as they pass.

## Key insight

Read in order, a search tree gives its values sorted, so all copies of a value come out side by side. Once the value changes, its count is final. So only the current run, the best run and the values that reached it need to be remembered.

## Questions that lead there

1. Show `question`. How would you find the most common value if this were any tree at all?
2. Show `count-all`, then step through it. At which step do you first know that a count is final?
3. How many entries does that need if all the values differ?
4. If you had a plain sorted list, where would the copies of one value be?
5. In what order would you read a search tree's nodes to get the values sorted?
6. The two 4s are on different levels of the tree. Where are they when the values are read in that order?
7. The value has just changed. Can the old one come back? So what can you forget?
8. Show `count-runs`, then step through it up to the second 4. The run is now longer than the best. What happens to the values already kept?
9. Step to the end. What changes when a run ties the best, rather than beating it?

## Traps

- **Only one answer.** Ask: "What if two values both appear twice?" Let them run `tie-two-ways`.
- **Runs that carry over.** Ask what the run length should be when the value changes. Let them run `stale-run-count`.
- **Keeping old values after a longer run.** Ask what a value seen once is doing in the answer when another was seen twice. Let them run `bushy-typical`.
- **Clearing the list on a tie.** Ask which values are lost when the second one ties. Let them run `mixed-sign-tie`.

## Prerequisites

- Search tree rules, here with repeats: the left side holds smaller or equal values, the right side larger or equal.
- Walking a tree in order with a stack, without recursion.
- Counting with a map, for the first approach.
