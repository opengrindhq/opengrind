## Pattern

A linear scan: check the indexes from 0 upward and stop at the first match.

## Key insight

Every later index is larger, so the first match we meet is the smallest. A miss rules out one index and nothing else. The remainders start over after index 9, but the values don't, so no index can be skipped.

## Questions that lead there

1. Show `question`. What do we return here, a value or an index?
2. What is the remainder of 3 divided by 10? Of 13? Of 10?
3. One index misses. What does that tell us about the indexes after it?
4. Two indexes match. Which one does the question want, and which end should we start from to meet it first?
5. We reach a match. Is there any reason to read on? Show `first-match`, then step through it.
6. The remainders start over at index 10. After ten misses, can we return -1? Show `past-nine`, then step through it.
7. When do we know that the answer is -1?
8. What goes wrong if we save each match and keep reading? Show `keep-last`, then step through it.
9. How many values do we read in the worst case, and could any method skip one?

## Traps

- **Stopping after index 9.** The code checks one round of remainders. Ask what is different about index 10. Let them run `wrap-to-ten`.
- **Starting at index 1.** Ask which value would make index 0 a match. Let them run `skip-zero-trap`.
- **Keeping the last match.** The code saves each match and reads on. Ask which match the question wants. Let them run `last-match-trap`.
- **Comparing the index itself.** The code tests `i == nums[i]` and forgets the remainder. Ask what index 10 can ever equal when values stop at 9. Let them run `far-index`.

## Prerequisites

- The remainder of a division, for numbers below 10 and above it.
- Lists and indexes counted from 0.
- A loop that can return before it ends.
