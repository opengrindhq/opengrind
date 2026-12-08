## Pattern

Counting pieces of a string where overlapping copies count, grouped by the stretch they sit in.

## Key insight

Inside one stretch of a repeated letter, every shorter piece of that letter is a sliding copy. A stretch of length `r` holds `r - k + 1` copies of a piece of length `k`. Those counts add up across stretches of the same letter, so the whole problem reduces to one table per letter.

## Questions that lead there

1. Take `bbbab`. Which one-letter pieces occur three times, and which longest one is it?
2. In `aaaaa`, list every place `aaa` starts. Do any of them overlap?
3. In a stretch of five a's, how many places start a piece of length one, two and three?
4. Does a piece of length two in one stretch of a's count toward a piece of length two in another stretch of a's?
5. Why is it enough to check only the stretches, and not every substring?

## Traps

- **Counting only the non-overlapping copies.** Ask: "How many times does aaa appear in aaaaa, counting the places it starts?" Let them run `overlap-trap`.
- **Counting only the whole stretch.** Ask: "Does a single a appear inside three a's in a row?" Let them run `run-of-three`.

## Prerequisites

- Scanning a string once, keeping track of where a stretch starts and ends.
- Counting with a table indexed by letter and length.
