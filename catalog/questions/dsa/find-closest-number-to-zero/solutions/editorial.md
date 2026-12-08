## Keep the best number and scan once

Each number has a distance from zero, and the answer is the number with the smallest distance. When two numbers share the smallest distance, the answer is the larger of them.

Start with the first number as the best so far. Then go through the list. For each number, compare its distance from zero with the best's. Replace the best when the number is nearer. If the distances are equal, replace the best only when the number is larger. A number and its negative are equally near, so the larger one wins the tie.

Walk through the example `[5, -7, 6]`:

| Number | Distance | Best so far | Action |
|---|---|---|---|
| 5 | 5 | 5 | start with it |
| -7 | 7 | 5 | 7 is not nearer, keep 5 |
| 6 | 6 | 5 | 6 is not nearer, keep 5 |

The answer is 5.

The list is read once, and only the best number is stored. So the time is O(n) and the space is O(1).

Two tie rules look reasonable but fail. Keeping the first of a tied pair misses a larger number that comes later. Keeping the smaller of a tied pair gets the sign wrong.
