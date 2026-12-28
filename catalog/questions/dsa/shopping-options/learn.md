## Pattern

Split four choices into two halves, sort the sums of each half, then count with two pointers that each move one way.

## Key insight

As the left sum grows, the room left in the budget never grows. So a right sum that is too expensive once is too expensive for every later left sum.

## Questions that lead there

1. Show `question`. What is the cheapest way to buy, and does it fit the budget?
2. How would you count every way with no cleverness? Show `every-way`, then step through it.
3. How many totals is that for 300 items in each list?
4. Look along one row of that grid. What do all its cells have in common?
5. So what is the only thing you need to know about the pants and the shirt? And about the shoes and the skirt? Show `pair-sums`, then step through it.
6. The sum 5 appears twice. Should one of them go?
7. Take one left sum. How much room does it leave, and which right sums fit in that room?
8. If the right sums are sorted, what do you know once you find the most expensive one that fits?
9. Now take the next left sum. Can a right sum that was too expensive before fit now? Show `count-rows`, then step through it.
10. When can you stop before the last row?
11. How many moves can the marker make in the whole run?

## Traps

- **Dropping a total that is exactly the budget.** The marker should move only when the right sum is more than the room. Let them run `exact-budget`: a strict comparison returns 1 instead of 2.
- **Removing repeated sums.** Equal sums come from different items, so each one counts. Let them run `all-combos-fit`: with repeats removed it returns 1 instead of 16.
- **Forgetting to sort.** Then one right sum that fits says nothing about those before it. Let them run `unsorted-prices`: without sorting it returns 0 instead of 9.
- **Not checking that the marker is still on the list.** When even the cheapest right sum is too expensive, the marker runs off the front. Let them run `example-3`: without the check, Python reads past the list and stops with an error.
- **Sending the marker back to the end for each left sum.** The answer is right, but the marker repeats the same moves in every row. Let them run `sloped-full`: it runs out of time.
- **Counting in a 32-bit integer.** In C++ or Java the count overflows. Let them run `all-max`: the answer is 8,100,000,000, and a 32-bit count comes out negative.

## Prerequisites

- Arrays and nested loops.
- Sorting a list, and what it costs.
- Counting choices by multiplying: three pants and two shirts make six pairs.
