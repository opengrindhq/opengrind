## Scan from each start

Pick a starting position. Walk right while the characters are `1`, and count one substring at each step. Do this for every starting position and add the counts. Each substring of 1s is found exactly once, by its start, so the total is right.

The walk is short for a short run, but a string of 100,000 ones makes about 5 billion steps across all starts: O(n²) time, O(1) space.

## Running count of 1s ending here

Every substring of 1s ends at some position. At a `1`, the substrings that end there are the ones that start somewhere inside the current run. If the run so far is `k` characters long, there are exactly `k` of them. A `0` ends every run, so the count drops to zero there.

Walk the string once. Keep `run`, the length of the current run of 1s, and `total`, the answer so far. At each character, add one to `run` for a `1` or reset it to zero for a `0`, then add `run` to `total`. At the end, return `total` modulo 1000000007.

Take `1101`:

| Position | Character | Run so far | Added | Total |
|---|---|---|---|---|
| 0 | 1 | 1 | 1 | 1 |
| 1 | 1 | 2 | 2 | 3 |
| 2 | 0 | 0 | 0 | 3 |
| 3 | 1 | 1 | 1 | 4 |

The answer is 4.

The total can reach about 5 billion, so use a 64-bit integer where `int` is 32 bits.

Complexity: O(n) time, O(1) space.
