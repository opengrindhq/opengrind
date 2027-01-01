## Pattern

Palindrome radii: find how far the text mirrors around every middle in one scan, then answer each question with one look.

## Key insight

A piece is a palindrome exactly when the match around its middle reaches its ends. Inside a palindrome already found, that reach can be copied from the mirror index, up to the palindrome's edge.

## Questions that lead there

1. Show `question`. The start is fixed. What is still open about each piece?
2. Which end is the first one worth trying, given `min_len`?
3. How would you test one piece by hand? Show `check-ends`, then step through it.
4. What does that cost when all 10,000 letters are the same?
5. Where is the middle of `bbb`? And of `bb`? How could every piece get a middle character?
6. Around one middle, how far do the two sides match? What does that say about every piece with that middle?
7. You have a long palindrome, and an index in its right half. What do you already know about that index?
8. How far can you trust what you copied? Show `scan`, then step through it. Stop at index 5.
9. Now the radii are known. How do you test the piece from one letter to another? Show `lookup`, then step through it.

## Traps

- **Forgetting the minimum length.** Ask which pieces are too short to count. Let them run `racecar-long-min`.
- **Copying the whole mirrored radius.** Ask what is known about letters past the brace. Let them run `ababb-middle`.
- **Only middles that are letters.** Ask where the middle of two equal letters is. Let them run `two-equal`.
- **Counting positions from 0.** The start is counted from 1. Let them run `second-letter`.

## Prerequisites

- Strings and indices.
- Checking a palindrome by comparing from both ends.
