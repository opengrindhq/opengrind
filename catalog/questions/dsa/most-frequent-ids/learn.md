## Pattern

The largest of many values while one value changes at a time: a segment tree over the IDs, where each node keeps the largest count in its range.

## Key insight

A step changes one count. If the largest count is kept for each half of the IDs, and each half of a half, then only the groups holding that one ID can change. That is one circle on each level, up to the root, and the root is the report.

## Questions that lead there

1. Show `question`. Why does the report go down after the third step?
2. What would you keep so that you can report after every step, with no cleverness at all? Show `recount`, then step through it.
3. In each row, which counts did the step change, and which were only read again?
4. How many reads could that be for 100,000 steps?
5. Could you keep just the largest count seen so far? Show `best-ever`, then step through it. What was missing when the leading ID lost its copies?
6. Split the IDs into two halves and keep the largest count of each. One count in the right half changes. What do you know about the left half?
7. What if you do the same inside each half, and again inside that? Show `one-path` at its start. What does each circle promise about the boxes it covers?
8. One box changes. Which circles could be wrong now? Step through `one-path`.
9. When ID 5 loses copies, where does the new report come from? Why did we not have to search for it?
10. How many circles does one step work out when IDs go up to 100,000?

## Traps

- **Keeping the largest count ever seen.** Ask what to report once the leading ID has no copies left. Let them run `leader-leaves`.
- **Reporting the count of the ID that just changed.** Ask whether another ID could have more. Let them run `example-1`.
- **Only ever raising the circles.** A circle must compare both its places again, because a count can fall. Let them run `lead-swap`.
- **Making the tree as wide as the number of steps.** The boxes are for IDs, and one step can name a very large ID. Let them run `biggest-values`.
- **Reading every count after every step.** It is right but slow when most IDs are different. Let them run `large-spread-ids`.

## Prerequisites

- Counting with a hash map.
- A binary tree kept in a list, with the parent of place `p` at `p // 2`.
