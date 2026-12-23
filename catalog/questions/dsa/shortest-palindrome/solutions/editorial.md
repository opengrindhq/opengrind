## Try every prefix

We may only add letters in front. So some front of the string has to stay as it is, and every letter after it needs a partner added before the string.

The front that stays must read the same both ways. The longer it is, the fewer letters are left over. So the task is to find the longest prefix that is a palindrome. A prefix is any run of letters from the start.

The simplest way is to try them all. Start with the whole string and compare letters from both ends. If two differ, drop the last letter and try again. The picture below runs this on `abacba`.

<figure data-figure="every-front"></figure>

The first front that passes is `aba`. The leftover `cba`, reversed, goes in front: `abcabacba`.

This is correct, because the longest front is tried first. One letter always passes, so a string with any letters gets an answer. An empty string is already a palindrome.

There can be `n` fronts, and checking one can read all its letters. That is O(n²) time, and O(1) extra space besides the answer. For 50,000 letters it is too slow, because every front is read again from scratch.

## Prefix table over the string and its reverse

A front is a palindrome when it equals its own reverse. The reverses of all the fronts are already in one place: at the end of the reversed string. The picture below lays each front of `aabaaa` under it.

<figure data-figure="under-reverse"></figure>

So we want the longest prefix of `s` that is also a suffix of the reversed `s`. A suffix is a run of letters that reaches the end.

Now walk along the reverse and keep `k`, how many letters of the front match so far. When the next letter agrees, `k` grows. When it doesn't, we don't have to start over. The last `k` letters read are known: they are the first `k` letters of `s`. So `s` itself tells us which shorter front still fits.

That is what the table stores. For each position, `fail` holds the length of the longest prefix that also ends there, not counting the whole run up to that position. This is the prefix table of the Knuth-Morris-Pratt algorithm, KMP for short.

One pass can build the table and use it. Join `s`, a `#`, and the reversed `s` into one string `t`. The first part teaches the table about `s`. The second part matches the reverse against it. In the picture below, watch letter 9: the match breaks, but the blue letter is kept.

<figure data-figure="slide"></figure>

The last entry is 5, so `aabaa` stays. The leftover `a` goes in front: `aaabaaa`.

### Why nothing is missed

After a mismatch, the table gives the longest shorter front that still ends at this place. Every front between the two has already failed on letters we read. So the walk never skips one that could reach the end.

Starting again from nothing is a common mistake here. On `aabaaa`, the match breaks after two letters, and one of them still counts. Drop it, and the walk ends with 2 letters matched instead of 5.

The `#` matters. Without it, a match could run from `s` into its reverse and grow longer than `s`. On `aaba`, the last entry would be 5, for a string of 4 letters. Nothing would be left over to mirror, and `aaba` is no palindrome.

Even lengths matter too. In `abba` the middle is between two letters. A search that grows only from single letters finds `a` and returns `abbabba`. The table compares whole fronts, so it has no such gap.

### Cost

Each step raises `k` by at most one, and each fall lowers it. So there are no more falls than rises, and the whole walk is O(n) time. The joined string and the table take O(n) space.
