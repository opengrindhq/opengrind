## Pick the largest total K times on each top call

Keep one total for each player. For top, find the largest total, add it to the sum, mark it used, and repeat K times. Each pick scans every player, so one top call costs O(K * n), where n is the number of players. That is correct, and for a small board it is the quickest thing to write. Its cost grows with both K and the number of players, so it is the first approach to replace once many players are on the board and top is asked often.

## Sort the totals on each top call (optimal)

Keep one total for each player. addScore adds to that player's total, and reset sets it back to 0. A player who is new starts at 0, so the first addScore is also just an addition. For top, sort all the totals from largest to smallest and add up the first K. The answer is exactly those K values.

Walking the first example, the adds are 20 and 10 for player 7, 35 for player 3 and 30 for player 9:

| Call | Totals (player: score) | Returns |
|---|---|---|
| add_score(7, 20), add_score(3, 35), add_score(7, 10), add_score(9, 30) | 7: 30, 3: 35, 9: 30 | |
| top(2) | sorted: 35, 30, 30 | 65 |
| reset(3) | 7: 30, 3: 0, 9: 30 | |
| top(2) | sorted: 30, 30, 0 | 60 |
| add_score(3, 5) | 3: 5 | |
| top(3) | sorted: 30, 30, 5 | 65 |

Each add and reset is O(1). Each top call is O(n log n), where n is the number of players. The space is O(n). Here there are at most 1000 players in total, so the sort is small.
