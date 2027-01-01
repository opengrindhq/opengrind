## Pattern

Greedy by counting: see what every best run of moves ends in, then build that string without making the moves.

## Key insight

Every zero after the first can be stepped left to the kept zero and used up. Each one pushes the kept zero exactly one place right, however many ones lie between.

## Questions that lead there

1. Show `question`. Which of the two moves leaves fewer zeros? What does it need side by side?
2. The other move makes the string smaller. Why would we ever use it?
3. In `101010` no two zeros touch. What would you do first? Show `apply-the-moves`, then step through it.
4. After a green move, where is the zero we keep? How far did it go?
5. Can the last zero ever be turned into a one?
6. How many moves could 100,000 characters take?
7. Did the number of ones between two zeros change where the kept zero went?
8. So what do we need to know about the string to place that zero? Show `count-zeros`, then step through it.
9. Add the first zero's position to the number of zeros. Can any move make that sum larger?
10. What if the string has no zero?

## Traps

- **Leaving the first zero in place.** Ask which of the two zeros in `00` becomes a one. Let them run `front-zeros-trap`.
- **Joining only zeros that already touch.** Ask what the second move is for. Let them run `one-lone-zero`.
- **Forgetting to subtract one.** The first zero doesn't push itself. Let them run `single-zero`.
- **Forgetting the ones at the front.** The kept zero starts at the first zero, and that may not be position 0. Let them run `ones-then-zeros`.
- **No zero at all.** Ask what the code places then. Let them run `all-ones`.

## Prerequisites

- Reading a string one character at a time, by position.
- Comparing two binary strings of the same length from the left.
