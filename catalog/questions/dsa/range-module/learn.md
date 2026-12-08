## Pattern

Track stretches, not single numbers, and keep the stretches sorted so that one search finds the one that matters.

## Key insight

A range can be huge, but the tracked set is only a few stretches. Stretches that stay apart and in order let one search answer a query, and an add or remove only touches the stretches it overlaps.

## Questions that lead there

1. The range can be a billion wide. What is a cheaper way to remember what is tracked?
2. If two tracked stretches touch, what does a query across the join need to see?
3. For a query, which stored stretch could possibly cover the left end?
4. When a range is removed from the middle of a stretch, what is left behind?
5. Once the stretches are sorted, which ones does an add or a remove touch, and why are they next to each other?

## Traps

- **Keeping touching stretches apart.** Ask what a query across the join needs. Let them run `touching-adds`.
- **Dropping a stretch whole on remove.** Ask what is left of a stretch after a cut through its end. Let them run `remove-cuts-edge`.
- **Trimming only one side of a remove.** Ask what happens to a stretch at each end of a removed range that spans several stretches. Let them run `remove-spans-pieces`.
- **Reading the first stretch before any exists.** Ask what the first query should see. Let them run `query-empty`.

## Prerequisites

- Sorted lists and binary search.
- Half-open ranges and how two ranges overlap.
