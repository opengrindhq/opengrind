## Pattern

Make every sum with a running total, then sort and count places. When the input is small, listing everything is a good answer.

## Key insight

A run that is one element longer has the same sum plus that element, so each new sum costs one addition. Once the sums are sorted, smallest first, the k-th largest is k places from the end.

## Questions that lead there

1. Show `question`. What are the runs of `[5, -2, 3]`, and what does each add up to?
2. What two things fix a run? How would you make sure you miss none? Show `from-scratch`, then step through it.
3. Look at the right grid. Which additions did we do more than once?
4. You know the sum of `[5, -2]`. How do you get the sum of `[5, -2, 3]`?
5. How many runs does a list of 100 elements have? Is that too many to write down?
6. All the sums are in a list. How do you find the one in place 4 from the largest? Show `running-total`, then step through it.
7. The sum 3 came up twice. How many places does it take?
8. What goes wrong if we keep each sum only once? Show `repeats-dropped`, and ask for the answer before the last step.
9. Which costs more here, making the sums or sorting them?

## Traps

- **Dropping repeated sums.** Ask: "Two runs both add up to 1. How many places do they take?" Let them run `dup-sums-trap`: the answer is 1, not 0.
- **Counting from the small end.** Ask where the largest sum is after sorting. Let them run `k-is-total`: the answer is -2, not 8.
- **One place too far.** Ask which index holds the largest sum when k is 1. Let them run `example-4`: the answer is 3, not 1.
- **Letting an empty run in.** Ask what a run must hold. Let them run `all-negative`: the answer is -1, not 0.
- **Sorting numbers as text in JavaScript.** Ask how it orders 15 and 2 by default. Let them run `rising`.

## Prerequisites

- Two nested loops over a list.
- Sorting a list, and reading an item by its index from the end.
