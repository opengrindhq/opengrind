## Pattern

Dynamic programming where each answer needs the smallest of the last `k` answers plus a jump, sped up by splitting the absolute difference into two cases and keeping a tree of minimums for each.

## Key insight

The cost of an index is the least total to reach it. A jump up costs this height minus the earlier one, and a jump down costs the earlier one minus this. So each total splits into a part that belongs to the earlier index and a part that belongs to this one. Keep cost − height and cost + height for each index. In height order, the lower indices are one block and the higher ones another, so each side needs one smallest number.

## Questions that lead there

1. Show `question`. Which indices can you jump to from index 0? What does each jump cost?
2. Why not always take the cheapest next jump? Show `cheapest-next`, then step through it.
3. Which indices can the last jump onto index 4 start from? What would you need to know about each of them?
4. Show `fill`, then step through it. Why is every cost already final when we read it?
5. How many costs does this read for 100,000 indices when `k` is just as large?
6. The earlier index is lower than this one. Write the total without the absolute value. Which part belongs to the earlier index alone?
7. What changes when the earlier index is higher?
8. Two higher indices are in reach. Do you need this height to say which one gives the smaller total? Show `split`, then step through it.
9. How would you put the lower indices side by side? Show `blocks`, then step through it.
10. What has to happen to an index that is more than `k` back?
11. A block can hold thousands of numbers. How could you know its smallest without reading them all? Show `tree`, one stage at a time.
12. One stored number changes. Which circles have to be worked out again?

## Traps

- **Taking the cheapest next jump.** Ask: "Where does this jump leave you?" Let them run `greedy-trap`.
- **Trying only jumps of 1 and k.** Ask: "Which lengths are allowed in between?" Let them run `skip-needed`.
- **Keeping an index after it is out of reach.** Ask: "How far back is index 0 now?" Let them run `example-1`.
- **Reading a whole row, not one block.** Ask: "What does cost − height give when the earlier index is higher?" Let them run `example-1`.
- **Leaving equal heights out of both blocks.** Ask: "Which side does an equal height belong to?" Let them run `two-equal`.

## Prerequisites

- Dynamic programming over a single list.
- Sorting indices by a key.
- What a segment tree gives you: the smallest number of any block, and the cost of changing one number.
