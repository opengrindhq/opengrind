## Keep or replace at each position

Walk the word from left to right and decide each position in turn. Either keep the letter, or start a run here and replace it with its length. A run can be any length, from one letter up to the rest of the word.

The one rule is that two replaced runs can never touch. So after writing a number, the next piece must be a kept letter. Checking the previous piece is what stops `11` from appearing as an answer.

Walk-through on `xy`:

| Position | Choice | Pieces so far | Next position |
|---|---|---|---|
| 0 | keep x | x | 1 |
| 1 | keep y | xy | 2, done |
| 1 | replace y with 1 | x1 | 2, done |
| 0 | replace x with 1 | 1 | 1 |
| 1 | keep y | 1y | 2, done |
| 1 | cannot replace, last piece was a number | | |
| 0 | replace both as 2 | 2 | 2, done |

The four answers are `xy`, `x1`, `1y` and `2`. The second run never starts right after the first number.

There are 2^n answers for a word of n letters, and each one is built in O(n) work, so the time is O(n * 2^n). The space is O(n) for the current form and the recursion.
