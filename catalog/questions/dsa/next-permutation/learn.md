## Pattern

Stepping to the next item in an order, by changing the list as far to the right as you can and by as little as you can.

## Key insight

Read from the right, the list ends in a tail that never rises. That tail is in its largest order, so nothing inside it can make the list larger. The value just before it is the one to raise. Because the tail is already in order, one walk finds the value to raise it to, and reversing puts the rest in its smallest order.

## Questions that lead there

1. Show `question`. When you compare two arrangements, which place decides?
2. With no cleverness at all, how would you find the next arrangement? Show `every-arrangement`, then step through it.
3. How many arrangements do 10 different values have?
4. To go up by as little as possible, should you change a value near the left or near the right?
5. Show `raise-one` at its start. Can the last value be raised? Can the one before it? Step until `i` stops.
6. What is true of every value in the grey tail? Why can't a change inside it make the list larger?
7. Which value in the tail should replace the one at `i`? From which end do you find it first? Step until the swap.
8. The list is now larger. What order should the tail be in? Step to the end.
9. Show `turn-round`. After the swap, does the tail still fall? So what can you do in place of a sort?
10. What if `i` finds nothing to raise? Show `wrap-around`, then step through it.
11. Say the smallest larger value appears twice in the tail. Which copy do you swap, and what happens to the tail if you take the other one?

## Traps

- **Swapping with the first larger value from the left of the tail.** The tail falls, so that is its largest value. Ask which larger value makes the smallest raise. Let them run `first-bigger-trap`.
- **Leaving the tail in its old order.** Ask whether a smaller tail would still give a larger list. Let them run `tail-not-reversed`.
- **Swapping with the leftmost of two equal values.** Ask whether the tail still falls after the swap. Let them run `equal-swap-targets`.
- **Forgetting the list that is already the largest.** Ask where the search for a value to raise ends up. Let them run `wrap-around-descending`.
- **Treating equal values as larger.** Ask what swapping two equal values changes. Let them run `all-same`, then `equal-in-tail`.

## Prerequisites

- Dictionary order on lists: the first place that differs decides.
- Swapping two values, and reversing a stretch of a list in place.
