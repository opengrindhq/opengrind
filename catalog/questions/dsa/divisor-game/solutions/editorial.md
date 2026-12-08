# Divisor Game

Each turn, the player picks a proper divisor `x` of the number on the board and drops the number by `x`. The player who cannot move loses. The question is only who wins from the start.

## Fill a table of wins

Work up from 1. The number 1 has no legal move, so it is a loss for the player to move. For each larger number, check every divisor. If some move leaves a losing number, the number is a win. Otherwise it is a loss.

This checks each number against every smaller candidate, so the time is O(n^2). The table takes O(n) space. At n = 1000 that is about half a million checks, which is fast enough, so this is a sound answer.

## Check whether n is even

The table shows a plain pattern: even numbers win, odd numbers lose. The reason:

- An odd number has only odd divisors. An odd number minus an odd number is even, so every move from an odd number leaves an even number.
- An even number can take 1 and leave an odd number, which is a loss for the opponent.

So Alice wins exactly when n is even. This takes O(1) time and O(1) space.

## Walkthrough

Take n = 10. It is even, so Alice wins. She takes 1 and leaves 9. The proper divisors of 9 are 1 and 3, so Bob can only leave 8 or 6. Both are even. Alice takes 1 again and leaves an odd number, and the same pattern keeps going until Bob is stuck.
