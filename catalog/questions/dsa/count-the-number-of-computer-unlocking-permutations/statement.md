We have `n` machines numbered from 0 to `n-1`, given as the array `complexity`, where machine `i` has level `complexity[i]`. Machine 0 starts open and acts as the root of the unlocking.

A machine `i` other than 0 may be opened using the credential of any machine `j` that was opened before it, with `j` smaller than `i` and `complexity[j]` strictly smaller than `complexity[i]`.

Count the sequences that begin with machine 0 and include every machine exactly once, where each machine can be opened at its own step. Give the count modulo `10^9 + 7`.

## Constraints

- `2 <= complexity.length <= 10^5`
- `0 <= complexity[i] <= 10^9`
