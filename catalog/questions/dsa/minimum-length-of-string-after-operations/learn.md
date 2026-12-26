## Pattern

Count the copies of each letter, then work out from the count alone how many must stay.

## Key insight

A move deletes two copies of one letter and needs three to start. So an odd count ends at one, and an even count ends at two. The order of the moves makes no difference.

## Questions that lead there

1. Show `question`. Where could a first move go, and which letters would it delete?
2. How would you find the answer with no cleverness at all? Show `by-hand`, then step through it.
3. How many moves would 200,000 copies of one letter need, and what does each one read?
4. What does one move do to the number of copies of its letter?
5. How many copies must there be for a move to fit? Does it matter what stands between them?
6. Start from seven copies. Where does the count stop? Show `how-low` up to the end of the first row.
7. What if you start from eight? Show the rest of `how-low`.
8. Does a move on one letter change the count of another? Show `each-letter`, then step through it.
9. So what do you add for each letter?
10. Which counts would break "keep two of every letter that repeats", and which would break "keep one of every letter"? Show `two-shortcuts`, one shortcut at a time.

## Traps

- **Keeping two copies of every letter that repeats.** Ask what one move does to three copies. Let them run `three-same`.
- **Keeping one copy of every letter.** Ask whether four copies can get down to one. Let them run `four-same`.
- **Making every move on a long string.** Ask how many moves `one-letter-long` needs. The answer is right, but far too slow.

## Prerequisites

- Counting with a map, or with an array of 26 counts.
- Odd and even numbers, and the remainder after dividing by 2.
