## Try every removal

Checking a palindrome is easy. The hard part is that any letter could be the one to remove.

The simplest way is to try them all. If `s` is already a palindrome, return `true`. Otherwise remove each letter in turn, and compare what is left with its reverse.

The picture below does this on `leverl`. Each row of the grid is the word with one letter missing. Watch how many rows fail before one works.

<figure data-figure="every-removal"></figure>

It is correct, because no removal is skipped. But there are `n` removals, and each one builds and reads a string of `n - 1` letters. That is O(n²) time and O(n) space. For 100,000 letters it is about 10 billion letters read, which is too slow.

## Walk in and allow one skip

Most of those rows never had a chance. To see why, compare the word from both ends: first with last, second with second from the end. A pair that matches needs no fix. So look at the first pair that differs.

<figure data-figure="two-suspects"></figure>

Only removing one of those two letters can help. So the algorithm is:

1. Put `left` on the first letter and `right` on the last. While the two letters match, move both in.
2. If they meet or cross, no pair differed. Return `true`.
3. At the first pair that differs, check the letters from `left` to `right` twice: once without the left letter, once without the right. Return `true` if either is a palindrome.

Moving two positions toward each other like this is called two pointers. The picture below runs it on the same word. The brute force read five rows of the grid. This reads parts of two.

<figure data-figure="one-skip"></figure>

### Why no other removal helps

Remove a letter between the pair, and the same two letters still face each other. They still differ.

Remove a letter outside the pair, and the letters from there up to the pair shift by one place. They can only match again if they are all equal, the nearer letter of the pair included. Then removing that letter of the pair gives the same string, and we check that one anyway.

### Why both checks are needed

The extra letter can be on either side. On `aaab`, removing the left `a` leaves `aab`, which fails. Removing the right `b` leaves `aaa`, which works. Code that only tries the left letter returns `false` here, and the answer is `true`.

### When both checks fail

The one removal is used, so each check is a plain palindrome check. A pair that differs there ends it. The word below fails both.

<figure data-figure="both-fail"></figure>

A common slip is to call the whole function again on what is left. That call may remove another letter, and so may the next, so every string passes.

This is also why counting the pairs that differ is not enough. In `xyz` only one pair differs, but removing `x` leaves `yz` and removing `z` leaves `xy`. Neither is a palindrome.

### When nothing has to go

If the walk ends without a pair that differs, `s` was a palindrome from the start.

<figure data-figure="no-mismatch"></figure>

### Cost

The walk reads each letter at most once, and so does each of the two checks. That is O(n) time. The checks read `s` in place, between two positions, so no new string is built. The space is O(1).
