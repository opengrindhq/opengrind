## Pattern

A difference array: record where each shift starts and stops, then add the changes up from left to right.

## Key insight

Only the sum of the steps on a letter matters, not their order. Every letter in a range gets the same step, so a shift needs two writes: add its step at the start, and take it away just past the end. A running total then gives every letter its net shift.

## Questions that lead there

1. Show `question`. Which shifts touch letter 3, and where does that letter end up?
2. How would you do it with no cleverness at all? Show `move-every-letter`, then step through it.
3. How many moves is that for 50,000 shifts that each cover 50,000 letters?
4. Look at letter 3 again. If its two shifts came in the other order, would it end somewhere else? So what single number does each letter need?
5. Every letter in a range gets the same step. Going left to right, at which letters does a shift start to count, and stop counting?
6. So what would you write down for one shift, and in which boxes? Show `two-boxes`, then step through it. Before the last step, ask what box 4 will hold.
7. Why is there one box more than there are letters?
8. Now you have only the changes. How do you get each letter's net shift back? Work out letters 0 to 2 by hand, then show `one-walk` to check.
9. In `one-walk`, letter 4 is an a that moves by -2. How do you turn that into a letter?
10. How far can one letter move in all? Is adding or taking off 26 once always enough?

## Traps

- **Ignoring the direction.** Ask what a back shift does to the letters it covers. Let them run `cancel-out`.
- **Stopping the shift at its last letter.** Ask whether the letter at the end of the range still moves. Let them run `end-cell-trap`.
- **Overwriting a box of changes.** Two ranges can start at the same letter, so a box is added to. Let them run `all-same-shift`.
- **Wrapping only once.** Ask how far one letter can move when many shifts cover it. Let them run `piled-shifts`.
- **A negative remainder.** In C++, Java and JavaScript, a negative number can leave a negative remainder. Let them run `wrap-back`.

## Prerequisites

- Arrays and a single pass over them.
- A running total.
- Reading a letter as a number from 0 to 25, and the remainder after dividing by 26.
