## Try every subarray

Check each subarray. For each one, try every position as the changed value. A position works when the values left of it are strictly increasing, the values right of it are strictly increasing, and, when the position sits between two values, those two are at least 2 apart, because a whole number has to fit strictly between them. This is correct but slow: about n^4 steps for n values, so it only suits small inputs.

## Join two runs around one changed value

Scan from the left and record, for each position `i`, how long a strictly increasing run ends at `i`. Scan from the right and record how long a run starts at `i`. The answer is the largest of these:

- a whole run that needs no change;
- a run ending at `i - 1`, plus the changed value at `i`;
- a run starting at `i + 1`, plus the changed value at `i`;
- a run ending at `i - 1`, the changed value at `i`, and a run starting at `i + 1`, when `arr[i + 1] - arr[i - 1] >= 2`.

The last case is the one people miss. The two neighbours of the changed value must be at least 2 apart.

Walkthrough on example-1, `arr = [3, 1, 2, 3]`. The left runs are 1, 1, 2, 3. The right runs are 3, 2, 1 from position 1 onward, with 1 at position 0. Position 0 as the changed value gives the right run starting at position 1 plus the changed first value: 3 + 1 = 4. That is the answer: change the first 3 to 0, and the whole array becomes 0, 1, 2, 3.

Complexity: O(n) time and O(n) space for the two run arrays. Each position is visited a fixed number of times.
