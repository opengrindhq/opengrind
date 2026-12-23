## Pattern

Rows that describe the same two people in either order: give each row's two names one fixed order, then group by them.

## Key insight

A pair has no direction, but each call stores one. Write the earlier name first and the later name second in every call, whoever dialled. Both directions then carry the same two values, so one grouping counts them together. No call is dropped.

## Questions that lead there

1. Four calls: which rows are between the same two people? (picture: calls)
2. How many pairs are there, so how many rows do we want? (picture: as-dialled)
3. If we group by the two name columns as they are, how many rows do Hal and Kit get, and why? (picture: as-dialled)
4. Suppose we keep only the calls where the earlier name dialled. Which pair disappears, and which pair's count is too small? (picture: one-way)
5. We need every call. What could we change about the row where Jo dialled Hal, so that Hal comes first? (picture: reorder)
6. For any call, how do you get the earlier of its two names, and the later one? (picture: reorder)
7. After that change, what do the two calls between Hal and Kit have in common? (picture: reorder)
8. What do we group by now, and what do we count and add in each group? (picture: bucket)
9. Hal and Kit had two calls of the same length. Should the total include one of them or both? (picture: lengths)

## Traps

- **Grouping by the names as they are.** A pair called both ways gets a row for each direction. Ask: "How many rows does one pair get when both people have dialled?" Let them run `both-directions`.
- **Ordering the names, but still grouping by who dialled.** The names look right, yet the pair is split again. Ask: "What in your grouping still depends on the direction?" Let them run `both-directions`.
- **Keeping only one direction.** Pairs that only the later name called vanish. Ask: "What happens to a pair where the later name always dialled?" Let them run `one-direction-only`.
- **Adding up distinct lengths.** Two calls of the same length count once. Ask: "Do two calls that last the same time count as two calls?" Let them run `many-calls`.
- **Stacking with repeats removed.** After the names are put in order, two equal calls look like one row and one is lost. Ask: "Are there still as many rows as calls?" Let them run `hub-person`.

## Prerequisites

- Grouping rows, then counting and adding within each group.
- Comparing two text values: which comes first.
- Taking the smaller or the larger of two values in one row.
