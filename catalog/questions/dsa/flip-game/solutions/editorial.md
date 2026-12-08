## Scan every neighbouring pair

A move needs two plus signs side by side. Walk the row from left to right and look at each neighbouring pair of signs. Wherever both are pluses, that pair is a move. Build the row after that move and add it to the answer.

Building a row takes a copy of the whole text, so each move costs time proportional to the row length. The row has at most one move per position, so the total time is `O(n^2)` for a row of length `n`. The space is `O(n^2)` as well, because the answer itself can hold up to `n` rows of length `n`. Nothing faster is possible, since the answer must be written out in full.

Walk-through with `+-++-`. The pairs are checked in turn: the first pair is `+-`, which is not a move. The second pair is `-+`, also not a move. The third pair is `++`, a move. Turning it into minuses gives `+----`. The last pair is `+-`, not a move. The answer is the single row `+----`.

Only the pairs that touch the end of the row need care. A loop that stops one step early would never see a pair at the very end of the row.
