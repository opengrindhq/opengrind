## Pattern

Two pointers moving inward from opposite ends, used on one word at a time, inside a walk that stops at the first word that passes.

## Key insight

A word is a palindrome exactly when its letters match in pairs: first with last, second with second from the end, and so on. Both letters of each pair are already in the word, so no reversed copy is needed. One pair that differs settles the word.

## Questions that lead there

1. Show `question`. Which word reads the same both ways? If two did, which one would we return?
2. How would you check one word with no cleverness at all? Show `reversed`, then step through it.
3. In that run, `ab` backwards is `ba`, and `ba` is in the list. Why doesn't that count?
4. How much extra memory does each reversed copy take? Which letters of `stone` were enough to rule it out?
5. When a word is read backwards, which letter comes first? So which two letters must be equal?
6. After that pair matches, which pair comes next? Show `pairs`, then step through it.
7. In `abca`, the pair `b` and `c` differs. Why is it safe to drop the word there?
8. How do you know that no pair is left? Try `pop`, then `abba`, then `a`.
9. What should the walk do once it finds a palindrome? Show `last`, then step through it.
10. What do you return when no word passes? How often is each letter compared?

## Traps

- **Checking only the end letters.** Ask whether abca reads the same both ways. Let them run `ends-match-trap`.
- **Going on after the first palindrome.** Ask which palindrome is returned when there are two. Let them run `first-of-two-trap`.
- **Dropping one-letter words.** Ask how many pairs a one-letter word has, and whether any of them can differ. Let them run `single-letter-word`.
- **Accepting only when the two positions meet.** Ask where they end up in a word with an even number of letters. Let them run `even-and-odd-lengths`.

## Prerequisites

- Reading a letter of a string by its position.
- Walking a list in order and returning early.
