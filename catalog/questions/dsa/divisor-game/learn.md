## Pattern

A two-player game where each move shrinks a number. The winner is the player who leaves the other with no move.

## Key insight

Decide each position from the smaller ones. A position is a loss when every move leads to a win for the opponent, and a win when some move leads to a loss.

## Questions that lead there

- What happens at n = 1? Who is stuck?
- If you move from an odd number, what kind of number do you leave?
- From an even number, which move leaves a losing number for your opponent?

## Traps

- Moving to the nearest even number feels safe, but it hands the opponent the win. It fails on `seven`.
- Treating only powers of two as wins fits the first cases and then breaks. It fails on `six`.

## Prerequisites

- Win and loss positions in simple two-player games.
- Divisors, and the modulo operator.
