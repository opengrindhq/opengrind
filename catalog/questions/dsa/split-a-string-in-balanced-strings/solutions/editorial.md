## Running difference

Give each `L` the value plus one and each `R` the value minus one. Walk the string from left to right and keep a running total. The total is zero exactly when the piece since the last cut has as many `L` as `R`. Each time the total returns to zero, count one more piece.

Cutting at the first zero is always safe. The rest of the string still balances, so a cut there never costs a later piece. Waiting for a later zero could only merge two pieces into one.

Take `RLLRRL`, which splits into three pieces:

| Letter | Total | Pieces so far |
|---|---|---|
| R | -1 | 0 |
| L | 0 | 1 |
| L | 1 | 1 |
| R | 0 | 2 |
| R | -1 | 2 |
| L | 0 | 3 |

The total hits zero three times, so the answer is 3.

Time is O(n): one pass over the string. Space is O(1): two counters.

Checking every possible cut and testing each piece would also pass, since the limit is 1000 letters. It is slower, and the single running total is simpler.
