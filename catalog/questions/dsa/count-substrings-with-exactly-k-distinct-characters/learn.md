## Pattern

A sliding window that counts, run twice. "Exactly k" is hard to count directly, so count "at most k" and take away "at most k - 1".

## Key insight

Cutting letters off the front of a substring never adds a different letter. So for a fixed end, every start inside the window fits, and the window's width counts them all in one step.

## Questions that lead there

1. Put up `question`. Does `aab` count here? Does `aa`?
2. How would you check every substring? Put up `every-start` and step through it. What does one row of the grid hold?
3. At a red cell, why is it safe to stop and skip the longer ones?
4. When does that stop never come? How many substrings is that for 100,000 equal letters?
5. Now fix the end. A substring has at most k different letters. Cut its first letter off. Can it have more than k now?
6. So for one end, if you know the earliest start that fits, how many starts fit?
7. Put up `two-passes` and step through the first pass. What does each step add to the total, and why?
8. When `c` joins, left moves past more than one letter. What tells it when to stop?
9. The blue cells have at most 2 different letters. Which of them do we not want, and how could the same code count those?
10. Step through the second pass. What do the blue cells with no cross have in common?
11. left and right only move forward. What does that say about the work in one pass?

## Traps

- **Adding one for each end.** Ask: "How many substrings end at the last letter of aaa when k is 1?" Put up the picture one-per-end and let them run `triple-run`.
- **Stopping after the first count.** Ask: "Does a substring with one letter count when k is 2?" Let them run `zzyyxzz-pairs`.
- **Checking every substring.** Ask: "When all the letters are equal and k is 1, does the inner loop ever stop early?" Let them run `one-letter-run`.
- **Leaving a zero in the counts.** Ask: "After a letter's last copy leaves the window, is it still one of the different letters?" Let them run `mixed-pairs`.

## Prerequisites

- Two pointers that only move forward.
- Counting copies of each letter with a hash map or an array.
