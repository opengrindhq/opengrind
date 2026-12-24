## Pattern

Dynamic programming with two states for each index: about to make an odd jump, or about to make an even one. A sorted list of the values to the right finds where each jump lands.

## Key insight

What happens after an index depends only on the index and the kind of the next jump. Every jump goes right, so filling from right to left answers each of these once, by copying an answer that is already there.

## Questions that lead there

1. Show `question`. Why does this start work? Which index would the odd jump from index 0 land on?
2. How would you check every start with no cleverness? Show `walks`, then step through it.
3. In the last step's grid, which jump was worked out twice? What must match for two walks to go on the same way?
4. So which two facts about each index are worth keeping?
5. For one index, the odd jump wants the smallest later value that is big enough. If the later values were in order, where would you look? And for the even jump?
6. Which end of the array should we start from, so the later values are ready? Show `landings`, then step through it.
7. When the second 50 arrives, which index should 50 stand for from then on? Why?
8. An odd jump has just landed. Which kind comes next, and so which answer do we copy? Show `fill`, then step through it.
9. Which of the two rows do we count, and why not the other?

## Traps

- **Taking the nearest index that passes.** Ask: "Is the first later value that is big enough always the smallest one?" Let them run `nearest-not-smallest`.
- **Forgetting the even jump.** Ask what kind of jump comes after the first. Let them run `needs-even-jump`.
- **Picking the later of two equal values.** Ask which index the rule takes, and what happens from each. Let them run `tie-for-odd-jump`.
- **Refusing to jump to an equal value.** Ask what "at least" and "at most" allow. Let them run `equal-run`.
- **Counting a start when either row is true.** Ask which kind the first jump always is. Let them run `example-1`.

## Prerequisites

- Arrays and a pass from right to left.
- Binary search in a sorted list, for the nearest value above or below.
- Filling in answers from smaller answers already worked out.
