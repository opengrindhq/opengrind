## Extend from every start

A valid piece is a run where each letter follows the one before, with `z` followed by `a`. From each position, extend the run one letter at a time for as long as it stays valid. Each piece you reach is a candidate answer.

Two pieces with the same last letter and the same length are the same text, so mark each piece by that pair. Count each mark once. This is correct, but a long run is walked from every start inside it. On a string that repeats the alphabet, every start runs to the end, which is about five billion steps. It is O(n * r) time, where r is the longest run.

## Keep the longest run that ends at each letter

Here is the key fact: a valid piece is fixed by its last letter and its length. If the longest valid run ending at letter `c` has length `L`, then the valid pieces ending at `c` are exactly the lengths `1` to `L`, since every shorter ending of a run is also a run. So each letter contributes its longest run, and the answer is the sum of the 26 longest runs.

Scan the string once. Keep the length of the run that ends at the current letter. If the next letter follows on, the run grows by one, otherwise it restarts at one. Store the longest length seen for each letter.

Walk through `s = "yzzab"`:

| Letter read | Run ending here | Best for that letter | Note |
|---|---|---|---|
| y | 1 | y: 1 | start |
| z | 2 | z: 2 | y then z continues the run |
| z | 1 | z: 2 | a repeat breaks the run; best stays at 2 |
| a | 2 | a: 2 | z then a wraps around and continues |
| b | 3 | b: 3 | a then b continues |

The total is 1 + 2 + 2 + 3 = 8. The loop reads each letter once and the table has 26 slots, so this is O(n) time and O(1) space.
