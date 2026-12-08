## Scan the rooms

Take the meetings in start order. Keep one entry per room, holding the time that room is next free. For each meeting, look for the first room that is free by its start. If there is one, the meeting takes it. If not, open a new room. The number of rooms at the end is the answer.

Taking the meetings in start order is what makes this correct: a room that is free now stays free for every later meeting that starts after it. But each meeting may scan every room, so with many long meetings the work grows fast: O(n * r) time, where `r` is the number of rooms, and O(r) space.

## Sorted sweep

The answer is the largest number of meetings running at the same moment. Sort the start times and the end times separately. Walk both lists together:

- If the next start comes before the next end, one more room is busy. Track the most rooms busy at once.
- Otherwise, the next end comes first, so a room is freed.

A start and an end at the same moment count the end first, because the meeting that ends has left when the new one starts.

On the first example, `intervals = [[1, 4], [2, 5], [7, 9]]`, the starts are `[1, 2, 7]` and the ends are `[4, 5, 9]`. The first two starts come before the first end, so busy rises to `2`. Then the start `7` comes after two ends, so busy falls to `0` and rises to `1`. The most busy at once is `2`.

This takes O(n log n) time for the sorting and O(n) space.
