## Pattern

Interval event sweep with two pointers or min-heap (maximum concurrent overlap).

## Key insight

The minimum number of independent groups is identical to the peak number of mutually overlapping intervals at any single point on the timeline. Sorting start and end points separately lets a two-pointer sweep determine the maximum overlap in O(n log n) time.

## Questions that lead there

1. If 4 intervals all cover the number 5, can any two of them share a group?
2. What is the minimum number of groups needed if the maximum overlap at any single point is k?
3. How does this problem relate to the classic Meeting Rooms II problem?
4. How should touching endpoints like [1, 3] and [3, 5] be handled?
5. Why is sorting starts and ends separately valid without losing track of paired intervals?

## Traps

- **Treating touching endpoints as disjoint.** Inclusive intervals sharing a single number intersect and fail `touching-endpoints-trap`.
- **Counting every interval that touches the running span.** A long interval hides that the short ones inside it can share a group, so this fails `nested-intervals-trap`.
- **Intervals with zero length.** Single-point intervals [x, x] are valid closed intervals, and two equal ones still clash; see `point-intervals`.
- **Identical intervals.** Multiple duplicate intervals must each go into a distinct group, failing `all-identical`.

## Prerequisites

- Sorting and two-pointer sweep lines.
- Meeting Rooms II and interval partitioning concepts.
