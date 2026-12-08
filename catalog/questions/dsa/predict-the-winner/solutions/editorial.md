## Search every line of play

Solve the game by recursion on the stretch still left. The player to move takes whichever end gives the better lead: the number taken, minus what the opponent can get ahead by on the rest. Each call makes two more calls on a stretch one number shorter, so the search doubles at every step. With 20 numbers that is O(2^n) time, and O(n) space for the recursion. It is correct, and with at most 20 numbers it passes every test. But it solves the same stretch over and over, so its work doubles with each added number.

## A table over every stretch

Let `best[l..r]` be the most the player to move can get ahead on the stretch from `l` to `r`. The opponent then faces the same game on what is left, so:

- take the left end: `nums[l] - best[l+1..r]`
- take the right end: `nums[r] - best[l..r-1]`

and `best[l..r]` is the larger of the two. A single number gives its own value. The first player wins when `best` for the whole array is zero or more, since a tie counts as a win.

Fill the table by stretch length, from 1 up to n. Each length needs only the table for one length shorter, so one row of n values is enough. That is O(n²) time and O(n) space.

## Walkthrough on the first example

The array is `[2, 9, 4]`.

| Stretch | Options | Best lead |
|---|---|---|
| `[2]` | the 2 | 2 |
| `[9]` | the 9 | 9 |
| `[4]` | the 4 | 4 |
| `[2, 9]` | 2 − 9 or 9 − 2 | 7 |
| `[9, 4]` | 9 − 4 or 4 − 9 | 5 |
| `[2, 9, 4]` | 2 − 5 or 4 − 7 | −3 |

The best lead on the whole array is −3, which is below zero, so the first player cannot win. The answer is `false`.
