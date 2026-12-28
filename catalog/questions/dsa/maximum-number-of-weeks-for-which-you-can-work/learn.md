## Pattern

Count, don't simulate: the largest project decides how long you can work, and the other projects keep its weeks apart.

## Key insight

Two weeks on the largest project always need a week on another project between them. If the other projects have `rest` milestones in all, the largest gets at most `rest + 1` weeks. So the answer is the smaller of the total and `2 × rest + 1`.

## Questions that lead there

1. Show `question`. After a week on project 0, which projects may you work on next?
2. If you planned one week at a time, which project would you pick first, and why? Show `week-by-week`, then step through it.
3. In `week-by-week`, why did the work stop with milestones still left?
4. How many steps would that take with 100,000 projects of a billion milestones each?
5. Which project is the first to be left alone? What do its weeks need between them?
6. Give each week on that project a row of its own. Show `too-few` and step to the first column. What does each row still need?
7. The others have 2 milestones. How many rows get a second week? Step to the end. Why can one more row still start?
8. So how many weeks is that, in terms of the others' milestones?
9. What if the others have more milestones than that? Show `enough`, then step through it.
10. In `enough`, why does project 2 never land twice in the same row?
11. So which two numbers do you compare, and why is the smaller one the answer?

## Traps

- **Leaving out the last week.** Ask: "With 4 milestones and 1, which project takes the first week, and which takes the last?" Let them run `one-short-of-cover`.
- **Always returning the total.** Ask: "What do you do once only the big project is left?" Let them run `example-3`.
- **Never comparing with the total.** Ask: "Can you work more weeks than there are milestones?" Let them run `equal-four-projects`.
- **Picking the first project that is allowed.** Ask: "With 2 milestones and 3, which project should go first?" Let them run `example-1`.
- **Adding in 32 bits.** Ask how large the total can get. Let them run `large-all-at-limit`.

## Prerequisites

- Finding a sum and a maximum in one pass.
- Arguing that no answer can be larger, then showing one that reaches it.
