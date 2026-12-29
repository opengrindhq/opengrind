## Pattern

Many small changes to one array, with the best block needed after each. A segment tree keeps a short summary of every stretch, so a change only redoes the summaries above it.

## Key insight

A deleted position can stay where it is as a gap: total 0, and −∞ for its prefix, suffix and best. Blocks pass over it at no cost, and none can start or end there. So deleting a value changes only its own positions and the nodes above them.

## Questions that lead there

1. Show `question`. What happens to the numbers on each side of a deleted copy?
2. How would you find the best block if nothing could be deleted?
3. How would you use that to try every deletion? Show `rerun`, then step through it.
4. With 100,000 different values, how many numbers does that read? How many of them did each deletion change?
5. Cut the array in half. Where can the best block be? What must you know about each half to score a block that crosses?
6. Show `build`, then step through it. How is each of the four numbers of a joined node chosen?
7. Now one position is deleted. Which nodes does that change, and which stay as they are?
8. What four numbers should a deleted position have, so that blocks pass over it but none is made of it alone?
9. Show `gaps`, then step through it. Why must the copies go back before the next value is tried?
10. How many joins does one position cause in the whole run? So what is the total cost?

## Traps

- **Cutting the array at the deleted copies.** Ask what sits next to what once they are gone. Let them run `join-across-gap`.
- **A gap that scores zero.** Ask which elements make up a block with that sum. Let them run `example-2`.
- **Forgetting to put the copies back.** Ask how many different values are missing by the second try. Let them run `mixed-signs`.
- **Leaving out the array as it is.** Ask what happens when there is only one value. Let them run `example-3`.
- **Joining the wrong edges.** Ask which edge of the left half touches the right half. Let them run `mixed-signs`.
- **Totals kept in 32 bits.** Ask how low the total of 100,000 elements can go. In C++ or Java, let them run `negative-heavy`.

## Prerequisites

- Kadane's algorithm for the best block of one array.
- A binary tree stored in a list, with the children of node `k` at `2k` and `2k + 1`.
- A hash map from each value to the list of its positions.
