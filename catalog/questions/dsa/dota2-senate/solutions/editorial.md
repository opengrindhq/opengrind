## Play the rounds one by one

Keep the senators still voting in a list. Each round, every active senator bans the nearest opponent after him, wrapping round to the start. Banned senators leave the list. Stop when one party is gone. This is easy to trust because it is the game as written, but each round scans the list again and again, so even one round can take O(n^2) time.

## Two lines of senators, pair the fronts

Put the Radiant senators in one line and the Dire senators in another, each in order of position. While both lines have someone, take the two fronts. Whichever is earlier in the string acts first and bans the other. The winner then goes to the back of his line, with his position moved on by the length of the string, so he waits behind everyone already queued for the next round. The party that still has someone in line wins.

Take `RRDRDD`. The lines start as Radiant `0, 1, 3` and Dire `2, 4, 5`.

| Pairing | Earlier | Result | Radiant line | Dire line |
|---|---|---|---|---|
| start | | | 0, 1, 3 | 2, 4, 5 |
| 0 vs 2 | 0 | Radiant wins, back as 6 | 1, 3, 6 | 4, 5 |
| 1 vs 4 | 1 | Radiant wins, back as 7 | 3, 6, 7 | 5 |
| 3 vs 5 | 3 | Radiant wins, back as 9 | 6, 7, 9 | |

The Dire line is empty, so Radiant wins. Each pairing removes one senator and keeps the winner, so the work is O(n) time and O(n) space.
