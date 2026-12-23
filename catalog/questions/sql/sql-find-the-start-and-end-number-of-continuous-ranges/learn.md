## Pattern

Gaps and islands: turning a sorted list with breaks into one row for each unbroken run.

## Key insight

Along a run, the id goes up by one and so does its place in the sorted list. So the id minus its place stays the same. A missing id makes the id jump while the place does not, and the difference goes up. It never comes back down, so every run has its own value to group by.

## Questions that lead there

1. Count up from the first id to the last. Which numbers are missing, and how many runs do they leave? (picture: tables)
2. Give each id its place in the sorted list. Why is 5 not at place 5? (picture: places)
3. Move down one row inside a run. How far does the id go up, and how far does the place go up? Now do the same across a missing id. (picture: places)
4. So what happens to the id minus its place along a run, and at a break? (picture: places)
5. Could two different runs ever end up with the same difference? Why not? (picture: places)
6. Every id now carries a value that names its run. How do you get one row for each run, with its first and last id? (picture: groups)
7. Suppose we start a new run only when the id rises by more than two. What happens at one missing id? (picture: wide-test)
8. The id 8 has no neighbour. What should its row look like, and which clause would lose it? (picture: alone)
9. A walk visits at most five ids of a run. What does it report for a run of sixteen? (picture: limit)
10. How could you find only the first ids, and only the last ids? Which end belongs to each start? (picture: pairing)

## Traps

- **Joining across one missing id.** The candidate starts a new run only when the rise is more than two. Ask: "Is 4 in the table, and what does that mean for 3 and 5?" Let them run `adjacent-one-gap`.
- **Dropping the id that stands alone.** The candidate keeps only groups with more than one id. Ask: "Is an id with no neighbours a run?" Let them run `lone-ids`.
- **Stopping a long run too soon.** The candidate walks up a run with a limit on the steps. Ask: "Your walk stopped at 104. Is 105 in the table?" Let them run `one-long-run`.

## Prerequisites

- Grouping rows, and taking `MIN` and `MAX` of a group.
- What a window function is, at least in outline.
- Reading from an inner query.
