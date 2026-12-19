## Try every subsequence

A shared subsequence can skip letters in either word, so there is no one way to line the two words up.

The plain way is to try them all. Each letter of `text1` is kept or dropped, and the letters kept, in order, are one choice. Check a choice by walking `text2` once, matching its letters in order. Keep the longest choice that passes. A choice no longer than the best so far can't beat it, so it is not checked.

The picture below runs this on the first example. Watch the tinted letters in `text2`: a choice fails when they are there, but in the wrong order.

<figure data-figure="every-choice"></figure>

This is correct, because every shared subsequence is one of the choices. But each letter doubles the number of choices, so `m` letters give 2^m of them. Each takes up to `m` steps to build and `n` to check, so the time is O(2^m · (m + n)). At 1000 letters it never finishes. The space is O(m), for the choice being checked.

## Table of prefix answers

Look at the last letter of each word. If they are the same letter, the answer can end with that pair. If they differ, at least one of them is not in the answer, so drop it. Either way, what is left is the same question on shorter beginnings of the words. So answer it for every pair of beginnings, shortest first, and keep the answers in a table.

The cell in row `i` and column `j` is the answer for the first `i` letters of `text1` and the first `j` letters of `text2`. Row 0 and column 0 are an empty beginning, which shares nothing, so they hold 0. Call the two last letters `a` and `b`.

- If `a` and `b` are the same, the cell is the cell up and left, plus one. That cell is the answer for both beginnings without `a` and `b`.
- If they differ, the cell is the larger of the cell above, which drops `a`, and the cell to the left, which drops `b`.

The picture below fills the table for the first example, one cell a step. Watch where each value comes from, in purple: a green cell is a match and takes the cell up and left plus one. Every other cell copies the larger of the cell above and the cell to the left.

<figure data-figure="table"></figure>

The bottom right cell is the answer for both whole words.

### Why each cell is right

When `a` and `b` match, ending the shared letters with them never loses. Take any longest shared subsequence of the two beginnings. If it does not end with this pair, its last letter can be moved onto `a` and `b`, or, if it uses neither, `a` can be added to it. It is no shorter after.

When they differ, the shared letters can't end by pairing `a` with `b`. So `a` is not used, or `b` is not used, or neither is. Dropping the unused one loses nothing, and the larger of the two cells covers both cases.

### The traps

Matching each letter as soon as you can fails on `abcd` and `bcdxa`. The first `a` matches the last letter of `bcdxa` and leaves nothing after it, so it finds 1. Skipping that `a` gives `bcd`, which is 3.

Counting the letters the two words share ignores order. On `abcd` and `dcba` every letter is shared, but only one can be read in order in both.

Looking for letters side by side finds only 1 on `abcd` and `acbd`. The answer is 3, from `abd` or `acd`.

### The cost

There are `m` × `n` cells, and each reads three cells already filled, so the time is O(m · n). A row needs only the row above it, so the code keeps two rows of `n + 1` cells. The space is O(n).
