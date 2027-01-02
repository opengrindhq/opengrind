## Pattern

One pass over the pairs, carrying the longest run for each possible last character. This is dynamic programming with two states, also called a state machine.

## Key insight

The next pair cares only about the last character of the run before it, and that is `0` or `1`. So keep the longest run that ends in each, and never decide a pair's order early.

## Questions that lead there

1. Show `question`. Which pairs change when their characters are swapped, and which stay the same?
2. Fix where the run starts. How would you order each pair after that? Show `every-start`, then step through it.
3. Look at the rows from 1 to 7. What work is being repeated?
4. Could we write every mixed pair as `01` and measure once? Show `zero-first`, then step through it.
5. In that picture, which order should the first pair have had? When could we have known?
6. Two runs stop at the same place and both end in `0`. Can the shorter one ever turn out better?
7. So how many runs must we remember after each pair?
8. What does `00` do to those two numbers? What does `11` do? What can a mixed pair do?
9. Show `two-runs`, then step through it. At each pair, ask for the two numbers before showing them.
10. Where does the longest run end in the last step? What would we miss if we only looked after whole pairs?

## Traps

- **Writing every mixed pair as 01.** Ask what the zeros after the first pair could have joined. Let them run `flip-trap-short`.
- **Checking only after whole pairs.** The run can stop on the 1 of a pair used as 10. Let them run `falling-blocks`.
- **Updating the run of zeros first.** On a mixed pair, the run ending in 1 needs the old run of zeros. Let them run `rising-pair`, where the mistake returns 3 for a string of 2.
- **Keeping the other run after a matching pair.** After 00 no run ends in 1, and after 11 none ends in 0. Let them run `repeat-blocks`.

## Prerequisites

- Reading a string two characters at a time.
- Keeping the best value so far during one pass.
