## Pattern

Count by the recent past: one count for each pair of last two rolls, moved forward one roll at a time (dynamic programming).

## Key insight

Only the last two rolls decide what may come next. Sequences that end with the same two rolls have the same futures, so one number can stand for all of them.

## Questions that lead there

1. Show `question`. Why do the second and third sequences break a rule?
2. You have a valid sequence and roll once more. Which earlier rolls can the new one clash with?
3. How would you count them with no cleverness at all? Show `written-out`, then step through it.
4. Look at the three tinted sequences. What can follow each of them? What does that make you want to store?
5. How many different pairs of last two rolls can there be? Does that depend on `n`?
6. Some sequences end in 3, and you add a 1. Which of them can't take it?
7. So how do you fill the box for 3, then 1? Show `add-a-roll`, then step through it.
8. What changes for the next roll? Show `roll-by-roll`, then step through it. Why do its boxes add up to the answer?

## Traps

- **Checking only the roll just before.** A value comes back one roll too soon. Let them run `seven-rolls`.
- **Letting a 1 follow a 1.** Their greatest common divisor is 1, so the factor rule alone allows it. Let them run `example-1`.
- **Taking away the wrong box.** To add a 1 after a 3, leave out the sequences that went 1, 3, not 3, 1. Mixing them up still gives the right count for three rolls. Let them run `example-2`.
- **Starting from pairs when there is one roll.** That returns 22. Let them run `one-roll`.
- **A subtraction below zero.** In C++, Java and JavaScript the remainder of a negative number is negative. Let them run `cap-run`.

## Prerequisites

- Greatest common divisor, and what it means for it to be 1.
- Filling a grid of counts from an earlier one.
- Keeping a count modulo a number.
