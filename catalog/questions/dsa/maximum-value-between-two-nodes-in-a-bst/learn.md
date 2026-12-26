## Pattern

Reason about the range before walking the tree. When an end of the range is known to be in the data, it can settle the answer.

## Key insight

The range stops at the larger of the two values, `high`, so no node in range is larger. And `high` is itself a node of the tree. So `high` is the answer, and the tree is never read.

## Questions that lead there

1. Show `question`. Which nodes are in range? Do X and Y count?
2. How would you find the largest one without any trick? Show `walk`, then step through it, and ask for the colour before each step.
3. Why did the walk go on below 20, when 20 is out of range?
4. Why is 22 not the answer?
5. Could we stop at the first node in range? Show `first-found`, then step through it. What did it miss, and where was it?
6. Show `ends` at its start. Where does the range start, and where does it stop?
7. Step on. Which values are crossed out? Of the ones left, can any be larger than the end of the range?
8. Is the end of the range only a limit, or is it a node? How do we know?
9. So what did the walk add?
10. Now suppose X and Y may be missing from the tree. Which of the two facts breaks?

## Traps

- **Taking the largest value in the whole tree.** Ask: "Does your answer depend on X and Y at all?" Let them run `trap-leaves`.
- **Taking the first node in range.** Ask whether a larger one can sit below it. Let them run `trap-first-seen`.
- **Forgetting that X and Y count.** Ask which values are left if the ends don't count. Let them run `two-nodes`.
- **Trusting that Y is the larger value.** Ask what happens when X is larger than Y. Let them run `reversed-order`.

## Prerequisites

- Binary trees, and walking one with a stack.
- What a range from `low` to `high` holds when both ends count.
