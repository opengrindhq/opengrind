## Pattern

Pick several different items at random by keeping the unused ones together. Each pick swaps to the front, and later picks start after it.

## Key insight

A repeat is possible only while a used index can still be drawn. One swap moves the pick to the front, out of the part we draw from. The unused indices can sit in any order, so the one that was in the way can take the free spot.

## Questions that lead there

1. Show `question`. How many indices may the answer hold, and what must be true of them?
2. How many values can the count take when low is 3 and high is 5? How would you pick one fairly?
3. What is the simplest way to avoid a repeat? Show `redraw`, then step through it.
4. Is every free index equally likely on each draw? Which draws were wasted?
5. When eleven indices are taken, how many draws in twelve are useful?
6. If all the indices were in a list, what could you do with one after picking it?
7. Taking it out leaves a gap. Does the order of the unused indices matter? So what could fill the gap in one move?
8. Where could the picked indices be kept, so no second list is needed? Show `swap-forward`, then step through it.
9. In the top row, why does the tinted part start one spot later each time?
10. Why may a spot pick itself?

## Traps

- **Leaving out the upper bound of the count.** Ask what is left to pick from when low and high are equal. A Python range that stops short of high then has no value to give. Let them run `full-range-trap`.
- **Keeping repeats.** Ask what stops the same index being drawn twice. Twelve draws with no check almost never give twelve different indices. Let them run `full-range-trap`.
- **Never letting a spot pick itself.** Ask what the last spot could swap with when all twelve are needed. Let them run `full-range-trap`. Then ask whether index 0 could ever come first.
- **Returning the whole list.** Only the first k spots are the answer. Let them run `empty-range`.
- **Swapping with any spot in the whole list.** The answers are still valid, so no test catches this. Ask how many runs two picks make, and whether 66 pairs can share them evenly.

## Prerequisites

- Lists, and swapping two positions.
- Drawing a random integer from a range, and knowing whether the range includes its end.
