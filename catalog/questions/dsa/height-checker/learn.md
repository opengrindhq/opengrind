## Pattern

Compare a row with the same values in sorted order, then count the places that differ.

## Key insight

The correct row is only a sorted copy, and the answer depends on which height sits at each place. Because the heights are small, the sorted row can be read straight from a tally of how many times each height appears, so the sort is not needed.

## Questions that lead there

1. Lined up correctly, what does place 0 hold? How do you know?
2. Does the answer depend on the order of the two rows, or only on what each place holds?
3. If a row goes down at one place, is that place necessarily wrong?
4. Since the heights run from 1 to 100, how could you build the sorted row without a sort?
5. When you tally a height that appears three times, how many places does it fill?

## Traps

- **Counting the drops.** Ask: "Does a drop from one place to the next show which place is wrong?" Let them run `descents-trap`.
- **Forgetting repeated heights.** Ask: "If two players of the same height stand in each other's sorted places, is either one wrong?" Let them run `duplicates-mixed`.
- **Sorting the wrong way.** Ask: "Which row is the correct one, shortest first or tallest first?" Let them run `descending`.

## Prerequisites

- Sorting a list and comparing two lists place by place.
- Counting occurrences with an array indexed by value.
