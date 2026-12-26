## Pattern

A suffix sum: walk from the end with one total, so each position reuses the sum of everything after it.

## Key insight

A letter is moved by its own shift and by every shift after it. So it needs all that the next letter needs, plus one more number.

## Questions that lead there

1. Show `question`. The shift at index 1 is applied. Which letters does it move?
2. How would you do it exactly as the question says? Show `each-prefix`, then step through it.
3. How many letters are visited in all, and how many is that for 100,000 letters?
4. If a letter moves 3 steps and then 5, how else could you get the same letter?
5. Pick a letter in the middle. Which shifts move it, and which never do?
6. Show `from-the-end` at its start. What does one column hold?
7. Compare a column with the one to its right. What is different?
8. So which letter should we do first, and what do we carry to the next? Step through `from-the-end`.
9. At the step where the total goes past 26, why can we keep the smaller number?

## Traps

- **Adding from the front.** Ask: "Does the first shift ever reach the last letter?" Let them run `prefix-trap`.
- **Moving only one letter.** Ask what the shift at index 1 does to the letter at index 0. Let them run `single-trap`.
- **Running off the end of the alphabet.** Ask what comes after z. Let them run `example-2`.
- **Letting the total grow.** In C++ and Java a 32-bit integer overflows. Ask how large the full sum can get, then let them run `huge-same`.

## Prerequisites

- Arrays and a single pass over them, in either direction.
- The remainder after dividing (modulo).
- Treating letters as numbers from 0 to 25.
