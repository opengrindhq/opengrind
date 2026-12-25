## Reverse each word and compare

A word can start and end with the same letter and still not read the same both ways, like `abca`. So a quick look at its ends doesn't settle it. We need a check that covers every letter.

The simplest one is to write the word backwards and compare. A word that equals its own reverse is a **palindrome**. Take the words in order, and return the first one that passes. If none does, return the empty string.

The picture below runs this on `["stone", "ab", "tot", "ba"]`. Watch the row of copies grow.

<figure data-figure="reversed"></figure>

This is correct, and it is fast enough. Each word is read a fixed number of times, so the time is O(total length), the number of letters in all the words. The waste is memory. Every word checked gets a full reversed copy, even `stone`, which its end letters `s` and `e` already rule out. A copy can be as long as the longest word, so the extra space is O(longest word).

## Compare the letters in pairs

Reading a word backwards puts its last letter first. So the first letter must equal the last, the second must equal the second from the end, and so on. **Both letters of each pair are already in the word, so no copy is needed.**

Put `left` on the first letter and `right` on the last. While they are on equal letters, move both one place inward. Stop when they differ, or when no pair is left. Moving two positions toward each other like this is called **two pointers**.

The picture below runs this on `["abca", "xyzx", "pop"]`. Watch the first two words: their ends match, but the next pair doesn't.

<figure data-figure="pairs"></figure>

### Why it is correct

`left` and `right` are always equally far from the two ends, so they stand on a pair that must match. One pair that differs rules the word out, whatever the other letters are. If no pair differs, the word equals its reverse.

There are two ways to run out of pairs. With an odd number of letters, `left` and `right` meet on the middle letter, which has nothing to match. With an even number, as in `abba`, they cross. The code tests for both with `left >= right`. A one-letter word starts that way, so it is returned at once.

We check words in list order and return at the first palindrome, so no earlier one can be missed.

### Traps

- **Checking only the end letters.** On the test `ends-match-trap`, this returns `abca`. The right answer is `pop`.
- **Going on after the first palindrome.** On the test `first-of-two-trap`, the second palindrome replaces the first, as the picture below shows.

<figure data-figure="last"></figure>

### Cost

Each letter is compared at most once, so the time is still O(total length). In the worst case that is no better than reversing. In practice a word is dropped at its first pair that differs, often after one look. What we always save is the copy: two positions take O(1) extra space.
