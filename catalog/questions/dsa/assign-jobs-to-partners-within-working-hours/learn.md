## Pattern

Work out the answer for every possible question once, when there are few of them, then look each one up.

## Key insight

A job is only a start hour and an end hour, so there are 300 different jobs at most. Anyone who covers a longer job around this one covers this one too, so each answer is the lowest of the partner with exactly those hours and its two longer neighbours'.

## Questions that lead there

1. Show `question`. What two things must be true before a partner can take a job?
2. How would you answer one job with no cleverness at all? Show `every-partner`, then step through it.
3. Which jobs make that slowest? How many checks is it for 100,000 partners and 100,000 of those jobs?
4. The day has 24 hours. How many different jobs can there be?
5. Show `block` up to every possible job. If every box held its answer, how would you answer a job?
6. Partner 0 works 21 to 23. Which boxes can they take? Show the rest of `block`.
7. Writing a whole block for each partner is a lot. If you know who covers 20 to 22, what does that say about 21 to 22?
8. Which two boxes does each box need, and in what order do we fill them? Show `fill`, then step through it.
9. What does a box that never changed mean? Show `lookup`, then step through it.

## Traps

- **Checking only the start hour.** Ask: "Is the partner still there when the job ends?" Let them run `start-only-trap`.
- **Filling from left to right.** The box on the right isn't final yet when it is read. Let them run `single-partner-fits`.
- **Taking only from the box above.** A partner who stays past the end of the job is missed. Let them run `identical-jobs`.
- **Writing over a lower number.** Two partners can work the same hours, and the later one must not replace the earlier. Let them run `same-window-twice`.
- **Returning the placeholder.** A box nobody reached must become -1. Let them run `no-partner-covers`.

## Prerequisites

- Reading and filling a grid with two loops.
- Comparing two time slots by their starts and ends.
