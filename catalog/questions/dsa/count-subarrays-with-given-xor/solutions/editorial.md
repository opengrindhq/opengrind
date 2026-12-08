## Check every subarray

A subarray is picked by its start and its end. Fix the start, then extend the end one element at a time, carrying the XOR of what you have covered so far. Each time it equals `target`, count one. This checks every subarray once: O(n^2) time, O(1) space. With 50,000 elements that is over a billion steps, too slow in Python.

## Count matching pairs of running values

Let `running` be the XOR of the first k elements, with `running` equal to 0 when k is 0. The stretch between two positions a and b has XOR equal to the running value at b combined with the running value at a, because the shared front cancels out. So the stretch equals `target` exactly when the earlier running value equals the later one combined with `target`.

Walk the array once. At each step, look up how many earlier running values equal the current running value combined with `target`, and add that to the answer. Then record the current running value. Starting the map with zero once makes stretches that begin at the first element count too.

Walkthrough on `[4, 2, 6, 2]` with `target` 4. The running values are 0, 4, 6, 0, 2.

| Element | Running | Need (running XOR 4) | Found earlier | Total |
|---|---|---|---|---|
| 4 | 4 | 0 | 1 | 1 |
| 2 | 6 | 2 | 0 | 1 |
| 6 | 0 | 4 | 1 | 2 |
| 2 | 2 | 6 | 1 | 3 |

The answer is 3. Time is O(n) and space is O(n) for the map of running values.
