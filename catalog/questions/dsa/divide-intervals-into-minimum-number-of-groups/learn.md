## Pattern

Counting how many intervals overlap at once: sort the starts and the ends separately, and sweep along both with two pointers.

## Key insight

The fewest groups is the most intervals that contain one same number. A start adds one and an end takes one away, and it makes no difference whose end it is. So the starts and the ends can be sorted apart and only counted.

## Questions that lead there

1. What is being asked? Show `question`. Which of these intervals can share a group?
2. Take the intervals in start order. How do you pick a group for the next one? Show `groups`, then step through it.
3. Stop where a group is opened although others are open already. What is true of every other group at that number? Could a cleverer plan have managed with fewer?
4. So what does the answer measure, if you forget about the groups?
5. How much work is it to look down every group, when 100,000 intervals all overlap?
6. When an interval ends, does it matter which one it was? Show `starts-and-ends`, then step through it.
7. For one number, how do you get the count of intervals that contain it from the dots alone?
8. Which dot should be taken next, and what does each kind do to the count? Show `sweep`, then step through it. Why can it stop before the last ends?
9. What if a start and an end fall on the same number? Find that step in `sweep`. Then show `touch`, and let them say what went wrong.

## Traps

- **Taking an end before a start on the same number.** Ask: "Does the first interval still contain that number?" Let them run `touching-endpoints-trap`.
- **Counting a new group for every interval that touches the stretch covered so far.** A long interval hides that the short ones inside it can share a group. Let them run `nested-intervals-trap`.
- **Forgetting intervals of one number.** `[5, 5]` is a real interval, and two of them still clash. Let them run `point-intervals`.

## Prerequisites

- Sorting a list of numbers.
- Walking two sorted lists together with two indices.
