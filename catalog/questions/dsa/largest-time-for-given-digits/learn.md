## Pattern

Brute force over a small, fixed set: when the candidates are few, build them all, drop the ones that break a rule, and keep the best.

## Key insight

Four digits make only 24 arrangements, so we can check them all and miss nothing. With two digits in each part, the larger text is also the later time.

## Questions that lead there

1. Show `question`. How many choices are there for the first slot? How many are left for the next one?
2. So how many arrangements do four digits have? Is that too many to check?
3. Which two checks make an arrangement a valid time? Show `arrangements`, then step through it.
4. Why does the whole row go when its first digit is a 4?
5. You have two valid times as text. Which box do you look at first to see which is later? Show `keep-latest`, then step through it.
6. Why does the comparison need two digits in each part?
7. Would placing the largest digits first save the work? Show `largest-first`, then step through it.
8. What do you hold before the first valid time, and what do you return if none turns up?

## Traps

- **Placing the largest digits first.** Ask: "Can the largest digit always start the hour?" Let them run `descending-trap`.
- **Allowing minute 60.** Ask: "What does the clock show one minute after 06:59?" Let them run `minute-trap`.
- **Dropping the leading zero.** Ask: "How is midnight written?" Let them run `zero-padding-trap`.
- **Comparing digits when you mean positions.** A check that the four digits differ throws away sets with a repeated digit. Ask how two ones can both be used. Let them run `repeated-digits`.
- **Stopping at a valid hour.** Ask what is left for the minute after the hour 06. Let them run `no-valid-hour`.

## Prerequisites

- Loops inside loops.
- Writing a number with a leading zero.
- Comparing two texts from the left.
