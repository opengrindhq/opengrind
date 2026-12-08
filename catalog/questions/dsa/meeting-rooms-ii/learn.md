## Pattern

Many meetings sharing a few rooms. The question is how many are running at the same time.

## Key insight

The answer is the most meetings running at one moment. Sort the starts and the ends apart. An end that falls at the same time as a start frees its room first.

## Questions that lead there

1. Which moment of the day is the busiest? How would you find it?
2. If you knew when each meeting starts and ends, could you count the busy rooms without assigning rooms to meetings?
3. What happens at a moment when one meeting ends and another starts? Who should be counted first?
4. How many events do you have to walk through, and in what order?

## Traps

- **Counting a start before an end at the same time.** Let them run `ties-trap`.
- **Reusing only the last room.** Let them run `last-room-trap`.

## Prerequisites

- Sorting a list of numbers.
- Walking two sorted lists together with two indices.
