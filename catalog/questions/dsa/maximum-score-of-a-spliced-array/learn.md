## Pattern

Kadane's algorithm on the differences between two arrays, run once for each array. One pass keeps the open stretch's change and the best change so far.

## Key insight

Swapping a stretch adds its differences to one sum and takes the same amount from the other. So each array needs only the stretch whose differences add up to the most. A front that adds up to less than zero only holds a stretch back, so drop it and start fresh.

## Questions that lead there

1. Show `question`. If you swap position 1 alone, what happens to each sum?
2. What if you swap positions 1 and 2 together? Show `one-swap` one stage at a time.
3. If you know how much the first sum changes, what do you know about the second?
4. How would you find the best swap with no cleverness at all? Show `every-stretch`, then step through it.
5. The green box and the orange box are different swaps. Why do we need both?
6. How many stretches is that for 100,000 positions? Which differences did each row add again?
7. Take two stretches that end at the same position. Show `front` one stage at a time. What do the later positions do to the gap between them?
8. So when should you drop the positions in front, and when do they cost nothing?
9. What do you need to remember while you walk once? Show `lift-first`, then step through it.
10. At position 2 in `lift-first` the change falls from 7 to 5. Why keep the stretch open?
11. What has to change to lift the other array? Show `lift-second`, then step through it.
12. In `lift-second` the open stretch is dropped at position 1, though it holds the best one. Why is the best gain still safe to use?

## Traps

- **Lifting only one array.** Ask: "Could a swap make the array that already looks bigger even bigger?" Let them run `other-side-gain`.
- **Never dropping a stretch.** The change below zero then drags down everything after it. Let them run `middle-peak`.
- **Using the last change, not the best.** The change can fall after its peak. Let them run `example-2`.
- **Adding a gain to the wrong sum.** Ask which array each difference helps. Let them run `example-1`.
- **Taking the larger value at every position.** That may need several separate swaps, and only one is allowed. Let them run `alternating`.
- **Swapping only the best single position.** Ask why the stretch should stop at one. Let them run `rising-falling`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running value and a best value at once.
