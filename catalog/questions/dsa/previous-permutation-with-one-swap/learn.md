## Pattern

A greedy scan from the right: change the list as late as you can, and by as little as you can.

## Key insight

The first place that changes decides how much smaller the list gets. So the swap should start at the last drop, the last value that is larger than the one after it. Everything after the drop is in order. So one walk from the right end finds the largest value below the dropped one, and a few more steps find its leftmost copy.

## Questions that lead there

1. Show `question`. When you compare two lists, which place decides?
2. With no cleverness at all, how would you find the answer? Show `every-swap`, then step through it.
3. When does a swap make the list smaller? What must be true of the two values?
4. Look at the grid at the last step. The answer is in the lowest row with a swap that isn't crossed out. Why does a lower row win?
5. How many swaps are there for 10,000 values, and what does each one cost to check?
6. Show `last-drop` at its start. How can you tell whether any value after position i is smaller, without looking at them all? Step until i stops.
7. The first value, 6, is larger than its neighbour as well. Why don't we use it?
8. Now one value has to go down. Which value in the tail should replace it? From which end do you meet it first? Show `pick-partner` and step until j finds one.
9. That value appears twice. Does it matter which copy you swap? Step to the end.
10. What happens without that check? Show `wrong-copy`, then step through it.
11. What if i finds no drop? Show `no-drop`, then step through it.

## Traps

- **Swapping with the rightmost copy.** Ask where the bigger value lands, and which landing place makes the larger list. Let them run `copy-trap`.
- **Using the first drop from the left.** Ask whether a later place could change instead. Let them run `falling-six`.
- **Swapping with the value right after the drop.** That is the smallest value in the tail, so the list falls too far. Ask which value makes the smallest step down. Let them run `dip-in-middle`.
- **Treating equal neighbours as a drop.** Ask what swapping two equal values changes. Let them run `sorted-with-repeats`.
- **Forgetting the list with no drop.** Ask where i ends up when nothing falls. Let them run `two-ascending`.
- **Rearranging the tail after the swap.** That gives the previous arrangement of all, but it takes more than one swap. Let them run `dip-in-middle` again.

## Prerequisites

- Dictionary order on lists: the first place that differs decides.
- Swapping two values in a list, and walking a list from the right end.
