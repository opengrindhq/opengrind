## Score each player, then compare

Score each player's list separately, in one pass. For turn `i`, check whether that player knocked down 10 pins in turn `i - 1` or turn `i - 2`. If so, the turn counts double. Add up the scores, then compare the two totals. Return 1 if player 1 is higher, 2 if player 2 is higher, and 0 if they are equal.

On the first example, player 1 has `[10, 2, 3]`:

| Turn | Pins | A 10 one or two turns before? | Turn score |
|---|---|---|---|
| 1 | 10 | no earlier turns | 10 |
| 2 | 2 | yes, turn 1 | 4 |
| 3 | 3 | yes, turn 1 is two turns back | 6 |

Player 1 totals 20. Player 2, with `[1, 1, 1]`, totals 3. The answer is 1.

Complexity: each list is read once, so the time is O(n). The extra space is a running total for each player, so O(1).

Note the rule for ties. Two equal totals return 0, even though neither player is ahead.
