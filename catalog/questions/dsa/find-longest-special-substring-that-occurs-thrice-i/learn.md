## Pattern

Counting in one pass: work out how many copies each stretch of one letter holds, and add them up by letter and length.

## Key insight

A stretch of `r` equal letters holds `r - k + 1` copies of its piece of length `k`, overlaps included. A one-letter piece can't cross a change of letter. So adding up the stretches of a letter counts every copy, and nothing has to be searched for.

## Questions that lead there

1. Show `question`. How many places does `bb` start? And `bbb`?
2. How would you find the answer with no cleverness? Show `every-piece`, then step through it.
3. How many times does that read the whole string?
4. Take five a's in a row. Where can a copy of `aa` start, and where can't it?
5. What happens to the count each time the piece grows by one letter? Can you write that as a sum?
6. Back to the first example. Can a one-letter piece start in the first b's and end in the last ones?
7. Do copies from the first b's and the last b's count together?
8. So what should we keep for each letter? Show `add-up`, then step through it.
9. When all the counts are ready, which end of a row do we read first, and when do we stop?

## Traps

- **Leaving out copies that overlap.** Ask: "How many places does aaa start in aaaaa?" Let them run `overlap-trap`, then show the picture of copies that share no letter.
- **Counting only whole stretches.** Ask: "Does a single a occur inside aaa, and how many times?" Let them run `run-of-three`.
- **Keeping only one stretch of a letter.** Ask whether copies from two places add up. Let them run `pairs-split`, where no single stretch has three copies of anything.
- **Nothing occurs three times.** Ask what to return for aab. Let them run `two-letters`.

## Prerequisites

- Reading a string once, keeping where the current stretch starts and ends.
- Counting in a table by letter and length.
