## Start a run at every element and extend it

Pick each position as a starting point. From there, walk right while the array keeps flipping between rises and falls. Stop when two neighbours are equal, or when two steps go the same way in a row. Record how long the run got, and keep the longest one seen.

This is correct, and easy to reason about. But a long zigzag makes every starting point walk almost to the end, so the same steps are checked again and again. For 40,000 elements that can mean hundreds of millions of steps, which is too slow in the worst case.

Time is O(n²) in the worst case. Space is O(1).

## Track two running lengths in one pass

The only thing that matters for the next step is which way the last step went. So keep two numbers as you walk the array. One is the longest valid run ending here with a rise. The other is the longest valid run ending here with a fall.

When the next step is a rise, the new rise-run is one more than the fall-run before it, since a rise can only follow a fall. The fall-run restarts at one. When the next step is a fall, the roles swap. When two neighbours are equal, both lengths restart at one, because no run can cross an equal pair.

Walk through [7, 2, 9, 4, 4]. Start with both lengths at 1.

- 7 to 2 is a fall. The fall-run is 1 plus the rise-run of 1, so it is 2. The rise-run restarts at 1. Best so far: 2.
- 2 to 9 is a rise. The rise-run is 1 plus the fall-run of 2, so it is 3. Best: 3.
- 9 to 4 is a fall. The fall-run is 1 plus the rise-run of 3, so it is 4. Best: 4.
- 4 to 4 is equal. Both lengths restart at 1. The best stays 4.

The answer is 4.

Time is O(n) and space is O(1).
