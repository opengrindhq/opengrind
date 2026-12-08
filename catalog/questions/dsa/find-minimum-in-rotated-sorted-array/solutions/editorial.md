## Scan for the drop

The list is an ascending run with one place where it steps down: the drop. The smallest value comes right after it. Walk the list from the second value, and the first value smaller than the one before it is the answer. If there is no drop, the list was never moved, and the first value is the smallest.

This is correct and simple. It is O(n) time, though, and the statement asks for O(log n), so it does not meet the requirement.

## Halve the range by comparing with the last value

Keep two positions, low and high, starting at the ends. While they differ, look at the middle value and compare it with the value at high. High starts at the last position, so this starts as the last value, and it changes as high moves.

If the middle is larger than the value at high, the drop lies after the middle, so every value up to the middle is too large to be the smallest. Move low past the middle. Otherwise the middle is not larger than the value at high, so the stretch from the middle to the end is in order and the smallest value could be the middle itself. Move high onto the middle, keeping it in range.

When low and high meet, that position holds the smallest value.

Walk through `[6, 7, 8, 9, 1, 2, 3, 4, 5]`, with positions 0 to 8:

| Low | High | Middle | Middle value | Value at high | Move |
|---|---|---|---|---|---|
| 0 | 8 | 4 | 1 | 5 | high to 4 |
| 0 | 4 | 2 | 8 | 1 | low to 3 |
| 3 | 4 | 3 | 9 | 1 | low to 4 |

Low and high now meet at position 4, so the answer is 1.

Each step halves the range, so the time is O(log n) and the space is O(1).
