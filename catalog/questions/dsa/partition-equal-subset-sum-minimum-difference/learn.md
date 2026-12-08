## Pattern

Decide for each element which group it goes in, while tracking which totals are reachable.

## Key insight

The gap of a split is the total minus twice one group's sum. So the goal is a reachable sum as close to half the total as possible. A table of reachable sums, updated once per element, gives that without listing every split.

## Questions that lead there

1. How many ways are there to split 100 elements into two groups?
2. If one group sums to s and the whole list sums to T, what does the other group sum to?
3. So which single number decides the gap?
4. What is the best value of s you could hope for?
5. If you add one more element to the list of reachable sums, what new sums appear?
6. In which order should the table be updated, so that no element is used twice?

## Traps

- **Sorting and splitting greedily.** Ask what the lighter group should take when the next element is too big to balance things. Let them run `greedy-trap`.
- **Checking only whether the total is even.** Ask whether an even total always allows two equal halves. Let them run `equal-only-trap`.
- **Using an element twice.** Ask which way the table update must run, and what happens if it runs the other way. Let them run `reuse-trap`.

## Prerequisites

- Arrays and a single pass over them.
- Boolean tables indexed by a number.
- Thinking about every way to split a set into two parts.
