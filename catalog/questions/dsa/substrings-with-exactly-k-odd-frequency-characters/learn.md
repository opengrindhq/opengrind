## Pattern

A running set of odd letters, kept in one number, with a table of how many times each set came up.

## Key insight

A substring's odd letters are the ones that switched between odd and even since the front before it. So each end needs only the earlier sets that differ from the set now in exactly k letters. With five letters, that is at most 10 lookups.

## Questions that lead there

1. Show `question`. Which letters are odd in `aabc`, and which in `abc`?
2. How would you check every substring? Show `every-substring`, then step through it. What can one more letter do to the number of odd letters?
3. A substring has too many odd letters. Can you stop extending it?
4. How many substrings does a string of 100,000 letters have?
5. You know the counts up to now, and the counts before the substring. What are the counts inside it? Show `two-fronts`, one stage at a time.
6. Do you need those counts, or only whether each is odd or even?
7. The substring must have exactly k odd letters. How far apart must the two sets be?
8. How many sets are exactly k letters away from the set now, with five letters?
9. Do you need to know where those sets were, or only how many times they came up? Show `running-sets`, then step through it.
10. What must the table hold before the first letter?

## Traps

- **Leaving out the empty start.** Ask what comes before a substring that starts at the first letter. Let them run `single-odd`.
- **Looking up only the same set.** Ask how many letters are odd between two equal sets. Let them run `example-1`.
- **Looking up every set up to k letters away.** Ask whether the question says at most k or exactly k. Let them run `example-2`.
- **Counting the current set before looking up.** Ask which substring starts and ends at the same point. Let them run `zero-odd-none`.
- **Stopping a start once it has more than k odd letters.** Ask what a second copy of a letter does. Let them run `all-same-even`.
- **A 32-bit total.** Ask how many substrings of 100,000 equal letters have an even length. Let them run `repeated-letters`.

## Prerequisites

- Switching one bit of a number with XOR.
- Counting how many times each value came up, in an array.
