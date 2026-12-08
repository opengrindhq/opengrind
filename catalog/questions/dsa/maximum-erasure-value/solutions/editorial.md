## Extend a run from every start

Pick a starting position. Walk to the right, adding values to a set and a running sum, and stop just before a value that is already in the set. Record the best sum. Do this for every starting position and keep the largest sum seen.

This is correct, because every run without repeats begins at some position, so it is checked. But runs overlap heavily. For an array of 100,000 values whose runs are 10,000 long, the same stretch is walked about 10,000 times. Time is O(n · L), where L is the longest run without repeats, which is O(n²) in the worst case. Space is O(L).

## Slide a window

Keep one run with its sum and the set of values in it. Take the next value. If it is already in the run, remove values from the front of the run until it is gone, subtracting each one from the sum. Then add the new value and record the sum if it is the best so far.

The run only ever grows at the back and shrinks at the front, so each value enters once and leaves at most once. Nothing is walked twice.

On `[3, 1, 4, 1, 5, 9]`, the run grows to 3, 1, 4 with sum 8. The next 1 repeats, so 3 leaves the front, then the first 1 leaves too. The run becomes 4, 1 with sum 5. Then 5 and 9 join, and the run 4, 1, 5, 9 has sum 19, the best seen.

Time is O(n), since each position is added and removed at most once. Space is O(V) for the values in the run, where V is the largest value, and it is at most 10,000 here.
