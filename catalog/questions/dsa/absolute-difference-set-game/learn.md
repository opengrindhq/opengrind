## Pattern

A game whose number of moves is fixed before it starts. Describe the finished set, count the moves, and check whether the count is odd or even (its parity).

## Key insight

The game always ends on every multiple of `g` up to the largest value, where `g` is the greatest common divisor (gcd) of the given values. Each move adds one number. With `n` values given and `biggest` the largest, there are `biggest / g - n` moves, whatever the players choose.

## Questions that lead there

1. Show `question`. Which differences can Alice add? What can Bob add after that?
2. Show `same-end` at its start, then step through it. Where do the two games differ, and where do they agree?
3. A move adds one number and removes none. If the end is always the same, what else is always the same?
4. Could you play one game and count? How long can a game last when the values go up to a billion?
5. Show `finished-set` at its start. No move is left. What does that say about every difference?
6. Can a move ever add a number above the largest one?
7. Step to the arrows. Why must 8 be in the set? Which numbers do the other arrows give?
8. Step to the second row. What goes wrong if 7 is in the set?
9. Step to the end. Why does the smallest number divide every given value, and why can no larger number do so?
10. So how many numbers does the finished set hold, and how many moves is that?
11. Show `count-moves`, then step through it. Why do more cells turn green when 6 arrives?
12. Who makes the last move when the count is odd? What if it is zero?
13. Show `forget-gcd`, then step through it. Which numbers does the wrong idea count that no move can add?

## Traps

- **Leaving out the gcd.** Ask: "Can an odd number ever be added to 4, 6 and 10?" Let them run `scaled-pair`.
- **Using the smallest given value as the gcd.** Ask: "Is 4 still the smallest number after Alice's move?" On 4, 6 and 10 the count even comes out below zero. Let them run `scaled-large`.
- **Counting only the differences at the start.** Ask: "Does a new number make new differences?" Let them run `example-3`.
- **Taking the last value as the largest.** Ask: "Does the input come sorted?" Let them run `random-large`.
- **Going by how many values are given.** Both 4, 6 and 5, 10 are two numbers, but the winners differ. Let them run `two-min` and `scaled-pair`.

## Prerequisites

- The greatest common divisor (gcd) of two numbers, and how to find it with remainders.
- Multiples of a number, and how many there are up to a limit.
- Odd and even counts when two players take turns.
