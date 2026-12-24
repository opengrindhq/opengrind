## Pattern

A single pass that fixes each pair of neighbours as it reaches it. Each fix leaves the part behind it correct.

## Key insight

A swap always moves the value at a place the way that place wants: a valley gets lower, a peak gets higher. The pair behind it held before, so it still holds. The pass never has to go back.

## Questions that lead there

1. Show `question`. Which places must be at most their neighbours, and which at least? Call them valleys and peaks.
2. Suppose the list were sorted. Which pairs would you swap to make peaks? Show `sorted-pairs`, then step through it.
3. Why is each new peak at least as large as both of its neighbours?
4. What does the sort work out that the zigzag never asks for?
5. Without sorting, look at place 0 and the value after it. When is that pair wrong, and how do you fix it?
6. Now you are at a peak that is too low, and you swap it with the next value. Did the peak go up or down?
7. The valley behind it was at most the old peak. Is it at most the new one?
8. So how much of the list is finished after each step? Show `one-pass`, then step through it.
9. Could you check only the pairs that start at an even place? Show `even-only`, then step through it.

## Traps

- **Checking only the even places.** Ask what a peak needs from the value after it. Let them run `rising-three`.
- **Using the same comparison at every place.** Swapping whenever the left value is larger pushes the list towards sorted order. Let them run `increasing`.
- **Starting the swaps at place 0 after sorting.** That puts the larger value on a valley. Let them run `pair-down`.

## Prerequisites

- Lists and indexes, and swapping two values.
- Telling even places from odd ones with the remainder.
