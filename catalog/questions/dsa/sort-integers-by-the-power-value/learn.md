## Pattern

Work out a sort key for every item, then sort by it. Remember each key's partial results in a map (memoization), because the items share the same work.

## Key insight

A number's power is one more than the power of the number after it. So a walk can stop at the first number whose power is already written, and the powers on the way are filled in going back.

## Questions that lead there

1. Show `question`. What is the power of 6, and how do you see it in the picture?
2. How would you find the power of any number with no cleverness at all?
3. Once every number has its power, how do you order them? What do you do when two powers are equal?
4. Show `every-walk`, then step through it. What do the rows have in common at the right end?
5. When two walks reach the same number, can they part again? Why not?
6. If you know the power of the next number, what is the power of this one?
7. Show `walk-back`, then step through it. Why are the powers filled in going back, and not on the way there?
8. Now walk from 3 when the power of 2 is written. Where can you stop?
9. Show `stop-early`, then step through it. Why do 4 and 5 need no walk?
10. After the sort, at which index is position `k`? Show `tie`, then step through it: which of 12 and 13 comes first, and why?

## Traps

- **Putting the larger number first on a tie.** Ask: "Two numbers share a power. Which one comes first?" Let them run `ties-by-value`.
- **Counting only some steps.** Ask: "Does halving a number count as a step?" Let them run `odd-steps-trap`.
- **Off by one on the position.** Ask: "Is the first entry position 0 or 1?" Let them run `tiny-pair`, where reading index 2 of two entries runs off the end.
- **Filling the path front to back.** The start is the farthest from the known number, so it must get its power last. Let them run `ties-by-value`.

## Prerequisites

- Sorting by a pair: the first part decides, and the second part breaks ties.
- Looking up and storing values in a map.
