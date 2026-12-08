## Pattern

Pairing up rows that describe the same two people, where the order of the two names in each row is arbitrary.

## Key insight

A call from Ana to Ben and a call from Ben to Ana describe the same pair. Put the two names in a fixed order first, then the pair is just two plain values you can group by.

## Questions that lead there

1. In the example, how many calls are there between Ana and Ben, counting both directions? Which rows did you count?
2. Look at the row where Ben dialled Cal. Under which pair does that call belong?
3. Does Cal's call to Ana belong to the same pair as a call from Ana to Cal? Does the direction matter for the pair?
4. If you group by the two name columns as they are, how many rows does Ana and Ben get on a table where Ben also dialled Ana? Would that be right?
5. Suppose you kept only the calls where the earlier name dialled. Which pairs would still appear, and which would vanish?
6. Is there a way to write each pair's two names so that the same two people always come out in the same order?
7. After you do that, what is left to group by, and what do you add up?

## Traps

- Grouping by the names as they are. They get one row per direction. Ask: "How many rows does the pair of Ana and Ben get if Ben ever dialled Ana?" Let them run `both-directions`.
- Keeping only one direction. Pairs called the other way vanish. Ask: "What happens to a pair where the later name always dialled?" Let them run `one-direction-only`.
- Adding up distinct durations. Two calls of the same length count once. Ask: "Do two calls that last the same time count as two calls?" Let them run `many-calls`.

## Prerequisites

- Grouping rows and counting them.
- Comparing text values with less-than and greater-than.
- Taking the smaller or larger of two values in one row.
- Reading a count and a sum for each group.
