## Pattern

Meet in the middle: list what each half of the input can do on its own, then join the two lists with two pointers.

## Key insight

Every subsequence is a left part plus a right part, so its sum is one left sum plus one right sum. Two short sorted lists stand for every choice, and one walk through them finds the closest total.

## Questions that lead there

1. Show `question`. What is the sum if you keep nothing? Is that allowed?
2. How would you find the answer with no cleverness at all? How many choices is that for 40 numbers?
3. How many choices would there be for 20 numbers? Could a computer list those?
4. Show `two-parts` up to the two halves. If you keep 11, -3 and 2, which part comes from each half?
5. Now show the whole grid. Is any choice missing? How long is each side?
6. How do you list every sum of one half? Show `half-sums`, then step through it.
7. We have two lists and a goal. What does sorting them buy us?
8. Take the smallest left sum and the largest right sum. Their total is below the goal. Can that left sum do any better?
9. And if the total is above the goal, which sum is finished? Show `walk`, then step through it.
10. Is the last total always the closest one? Look at the gaps in `walk`.
11. What should happen when a total equals the goal? Show `exact`.
12. How many steps can the walk take when each list has a million sums?
13. What if you looked up only the first right sum that is big enough for each left sum? Show `one-side`, then step through it.

## Traps

- **Looking on one side only.** For each left sum, they look up the first right sum that is big enough and stop there. Let them run `neighbour-below-trap`.
- **Leaving out the empty part.** Without a starting 0 in each half, no choice can come from one half alone. Let them run `example-3`, where the list is a single 8.
- **Moving the wrong pointer.** Ask: "The total is too low. Will a smaller right sum help?" Let them run `example-1`.
- **Stopping when the gap grows.** In `example-4` the gaps go 7, 3, 4, then 2. Let them run it.
- **Forgetting to sort.** The walk's reason for dropping a sum needs sorted lists. Let them run `eight-mixed`.

## Prerequisites

- Listing the subsets of a small list.
- Two pointers on a sorted list, such as finding a pair with a given sum.
- What doubling does: 2^20 is about a million, 2^40 about a trillion.
