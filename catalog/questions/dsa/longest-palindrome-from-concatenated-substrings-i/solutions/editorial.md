## Join every piece of s to every piece of t

The palindrome may use both strings or only one, and its pieces may start and stop anywhere. We don't know where.

So try everything. Take every piece of `s` and join it to every piece of `t`. Keep the longest word that reads the same both ways. A piece may be empty, so try the empty one in each string too. That covers an answer made from one string alone.

The picture below does this for `s = "abb"` and `t = "cba"`. Each row is one piece of `s`, and each column one piece of `t`. Each step takes the pieces of `s` with one start.

<figure data-figure="every-join"></figure>

No join is skipped, so the answer is right. Leaving out the empty pieces breaks it. On `s = "abc"`, `t = "xyyx"`, the answer is `t` alone, 4 long, and no join of two non-empty pieces is a palindrome.

A string of 30 letters has 465 non-empty pieces. That makes about 217,000 joins, each up to 60 letters long, so it is fast enough here. The time is O(n² · m² · (n + m)) for lengths `n` and `m`. The space is O(n + m), for the word being checked.

## Match the two ends, then add the best middle

The direct way rereads the same letters thousands of times. Most joins fail at once, because their first and last letters differ.

So choose those two letters first: one in `s` where the word begins, and one in `t` where it finishes. They must match. Then the next two letters inward must match, and so on. When this stops, the middle that is left comes from one string alone.

That middle is a palindrome inside `s` that starts at its next letter, or one inside `t` that ends at its next letter. Both lengths can be worked out before we start.

### The palindromes inside each string

Every palindrome has a middle, which is a letter or a gap between two letters. Growing outward from each middle finds them all. For each letter, we note the longest palindrome that starts there and the longest that ends there.

The picture below does this for the same two strings.

<figure data-figure="middles"></figure>

We need the first list for `s` and the second for `t`.

### The walk inward

The picture below tries each first and last letter on them too. Blue letters are matched pairs, and orange letters are the middle. The length is two for each pair, plus the middle.

<figure data-figure="ends-in"></figure>

The best is 5: `ab` matches `ba`, and the second `b` of `s` sits in the middle.

When the first two letters differ, there are no pairs. The middle rule then gives the longest palindrome in one string, so those answers need no extra code.

### Why matching as far as possible is safe

Suppose the next letters match, but we stop there and take a middle from `s`. That middle also ends in its own first letter. The matching letter in `t` can do that last letter's job. So carrying on gives a word at least as long. The same holds for a middle from `t`.

The middle may come from either string. On `s = "xaq"`, `t = "zqax"`, all of `s` is matched, and `z` in `t` is the middle. Looking only in `s` gives 6, but the answer is 7.

Searching the one long word `s + t` fails too. With `s = "ab"` and `t = "ca"`, that word is `abca`, and its longest palindrome is 1 long. The answer is `aca`, which leaves out the `b`.

### Cost

There are `n · m` choices of first and last letter. Each walk matches at most `min(n, m)` pairs. Growing the palindromes takes O(n² + m²). So the time is O(n · m · min(n, m) + n² + m²). The lists take O(n + m) space.
