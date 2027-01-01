## Pattern

A running set of odd letters, kept as one bit each, with a hash map that counts how many times each set came up.

## Key insight

A palindrome has one middle place, so at most one letter may appear an odd number of times. A substring's odd letters are the ones that changed between the front before it and the front at its end. So each end needs only the earlier fronts with the same set, or a set one letter apart.

## Questions that lead there

1. Show `question`. Why does `abb` count, and why does `ab` not?
2. Two equal letters are easy to place in a palindrome. Where do they go? What about a letter without a partner? Show `middle-place`, one stage at a time.
3. So what must be true of the letter counts? Do you need the counts themselves, or something smaller?
4. How would you check every substring? Show `every-substring`, then step through it. What does one more letter change?
5. A substring fails. Can you stop extending it?
6. How many substrings does a text of 5,000 letters have? What work is repeated?
7. You know which letters are odd up to now, and which were odd before the substring. Which are odd inside it? Show `shared-front`, one stage at a time.
8. How far apart may those two sets be, if the substring counts?
9. With 26 letters, how many different sets is that to look for?
10. Do you need to know where those sets were, or only how many times each came up? Show `running-letters`, then step through it.
11. What must the table hold before the first letter?

## Traps

- **Looking up only the same set.** Ask whether a single letter is a palindrome. Let them run `two-different`.
- **Looking up only the sets one letter apart.** Ask how many letters are odd in a pair of equal letters. Let them run `two-same`.
- **Leaving out the empty start.** Ask what comes before a substring that starts at the first letter. Let them run `one-letter`.
- **Stopping one letter short of z.** Ask which bit z has, and whether the loop reaches it. Let them run `xyz-trap`.
- **Counting the current set before looking up.** Ask which substring starts and ends at the same point. Let them run `two-different`.
- **Remembering that a set came up, but not how often.** Ask how many fronts of the fourth example have only the letter a odd. Let them run `example-4`.
- **Stopping at the first failure when checking every substring.** Ask what a second b does to the piece ab. Let them run `example-4`.

## Prerequisites

- Flipping one bit of a number with XOR.
- Counting how many times each value came up, in a hash map.
