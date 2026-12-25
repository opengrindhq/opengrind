## Pattern

A running set of odd-or-even flags, kept in one number, with a table of how many times each set came up.

## Key insight

A substring's odd letters are the ones where the set before it and the set at its end differ. So each end needs only the earlier sets that are equal or one letter apart, and with ten letters that is 11 lookups.

## Questions that lead there

1. Show `question`. Why does `bbc` count, and why does `ab` not?
2. Do you need the count of each letter, or something smaller?
3. How would you check every substring? Show `every-substring`, then step through it. What does one more letter change?
4. A substring fails. Can you stop extending it?
5. How many substrings does a word of 100,000 letters have?
6. You know which letters are odd up to now, and which were odd before the substring. Which are odd inside it? Show `front-cancels`, one stage at a time.
7. How far apart may those two sets be, if the substring is wonderful?
8. How many earlier sets is that to look for, with ten letters?
9. Do you need to know where those sets were, or only how many times they came up? Show `running-flags`, then step through it.
10. What must the table hold before the first letter?

## Traps

- **Leaving out the empty start.** Ask what comes before a substring that starts at the first letter. Let them run `one-letter`.
- **Looking up only the ten flips.** Ask how many letters are odd in a pair of equal letters. Let them run `aa`.
- **Looking up only the same set.** Ask whether one odd letter is allowed. Let them run `example-1`.
- **Stopping at nine letters.** Ask which bit the letter j has, and whether the loop reaches it. Let them run `jaj-trap`.
- **Counting the current set before looking up.** Ask which substring starts and ends at the same point. Let them run `ab`.
- **A 32-bit total.** Ask how many substrings a word of 100,000 equal letters has. Let them run `all-a-max`.

## Prerequisites

- Flipping one bit of a number with XOR.
- Counting how many times each value came up, in an array or a hash map.
