## Table over both strings

Let `ok[i][j]` be true when the first `i` name letters can produce the first `j` typed letters. The typed letter `j` must equal name letter `i`. It then either starts name letter `i`, so `ok[i-1][j-1]` must be true, or it repeats name letter `i` from the typed letter before it, so `ok[i][j-1]` must be true. The answer is `ok[n][m]`.

This is O(n·m) time and space. At the limits that is about a million cells: fine for a first answer, but it keeps far more than the question needs.

## Walk both strings once

Keep a position `i` in the name, and walk the typed text one letter at a time. When the typed letter equals name letter `i`, move `i` forward. Otherwise the letter must repeat the letter just before it. If it does not, the answer is no. At the end, every name letter must have been matched.

Matching a name letter as soon as it appears is safe. A run of equal typed letters either begins the next name letter or repeats it, and the rest of the run is only repeats. This is O(n + m) time and O(1) space.

On the first example, name `lol` and typed `lloool`:

| Typed letter | Name position `i` before | Action | `i` after |
|---|---|---|---|
| `l` (1st) | 0 (`l`) | match | 1 |
| `l` (2nd) | 1 (`o`) | repeat of the `l` before it | 1 |
| `o` (1st) | 1 (`o`) | match | 2 |
| `o` (2nd) | 2 (`l`) | repeat of the `o` before it | 2 |
| `o` (3rd) | 2 (`l`) | repeat of the `o` before it | 2 |
| `l` (last) | 2 (`l`) | match | 3 |

Position 3 is the end of `lol`, so the answer is true.
