## Pattern

Merge sort on the running totals, with a count added: before two sorted halves are merged, count the pairs between them.

## Key insight

Every stretch is a later running total minus an earlier one. For a fixed later total, the earlier totals that work lie in one window. When the earlier totals are sorted, that window is one unbroken run, so its two ends give the count.

## Questions that lead there

1. Show `question`. Which stretches of this list total 0 to 3?
2. How can you get the total of any stretch from two running totals? Why does the list of running totals start with 0?
3. Show `every-range`, then step through it. What is one cell of the triangle?
4. How many cells is that for 100,000 numbers?
5. The range is 3 to 5 and the later total is 4. Which earlier totals work?
6. If the earlier totals were sorted, where would those sit? What would you need to find to count them?
7. What goes wrong if you sort all the running totals first?
8. Split them in half. If you sort inside each half, does any left total stop being before a right total?
9. So when is a pair counted, and how many times? Show `merges`, then step through it.
10. Now look inside one merge. Show `windows`, then step to the last merge. What makes a left total too small, and what makes it too big?
11. The right totals are sorted too. Which way does the window move? What does that say about the cost of one level?

## Traps

- **Leaving out the top end of the range.** Ask: "What happens to a stretch whose total is exactly the upper bound?" Let them run `upper-bound-hit`.
- **Assuming the running totals only grow.** Ask what a negative number does to them. Let them run `zeros-and-cancel`.
- **Counting only across the middle.** Ask whether a stretch can have both its totals in the left half. Let them run `repeats-in-range`.
- **Swapping the window's ends.** Taking away the upper bound, the bigger number, gives the low end. Ask for the window of 4 when the range is 3 to 5.
- **Adding in 32 bits.** Ask what two numbers near two billion add up to in a 32-bit integer.

## Prerequisites

- Running totals (prefix sums).
- Merging two sorted lists, and merge sort.
- Binary search for the first item not below a value.
