## Simulate the queue

Keep the array as a queue. Look at the front. If it is the smallest value still left, remove it. Otherwise move it to the back. Count every move and every removal.

This is correct because it follows the rules one step at a time, with nothing skipped. It is slow, though. In the worst case the front has to travel past almost everything before each removal, so the time is `O(n^2)`. The queue itself takes `O(n)` space. It is too slow for the largest inputs, such as a descending array or a random array with 100,000 values.

## Walk the values in order with a Fenwick tree

The values leave in sorted order, so visit them from smallest to largest. Keep a counting structure over the original positions that marks which spots still hold an element.

For the next value, the front has to pass only the elements still present between it and that value's spot. Emptied spots cost nothing. If the spot is behind the front, count from the front to the end and from the start up to the spot. Add one for the removal, then clear that spot from the structure. Each count takes a few steps, so the whole walk is `O(n log n)` time and `O(n)` space.

Walkthrough on Example 1, `nums = [5, 1, 4]`, which should give 4. The values in sorted order are 1 (position 1), 4 (position 2) and 5 (position 0). The front starts at position 0.

| Value | Position | Front before | Moves | Operations so far |
|---|---|---|---|---|
| 1 | 1 | 0 | 1 (the 5 is passed) | 2 |
| 4 | 2 | 2 | 0 | 3 |
| 5 | 0 | 3 | 0 | 4 |

For the value 1, only the 5 remains between the front and position 1, so it costs one move, plus the removal. The front then sits at position 2. For the value 4, nothing remains between the front and position 2, so it costs only its removal. The front moves past position 2 to position 3, which is past the end. The value 5 is behind the front, so the count wraps round to the start. Nothing lies between the front and the end, and nothing lies before position 0, so it costs only its removal. The total is 4.
