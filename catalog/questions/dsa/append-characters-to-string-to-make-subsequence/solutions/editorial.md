## Try each prefix of t

Whatever is added to `s` goes after `s`, so the letters of `t` that are already in `s` must come first, in order. Those matched letters form a prefix of `t`. The answer is the number of letters after that prefix.

The direct way is to test prefixes. Start with all of `t`. Check whether it is a subsequence of `s` by scanning `s` from the front. If it is not, try one letter shorter, and so on. Each check can scan all of `s`, and there may be `|t|` checks, so the work is O(|t| × (|s| + |t|)). With both strings at 100,000 letters, that is far too slow.

## Match t against s in one pass

Keep one number: how many letters of `t` are matched so far. Walk through `s` once. When the letter of `s` equals the next unmatched letter of `t`, count one more match. Otherwise, move on to the next letter of `s` and keep the count.

Matching a letter as soon as it fits is always the right choice. A later letter of `s` could only fit the same spot or a later one, so taking the first one leaves the most of `s` for the rest of `t`.

On the first example, `s = mango` and `t = gym`. The count starts at 0 and waits for `g`. The `m`, `a` and `n` do not match. The `g` at position 3 matches, so the count is 1 and now waits for `y`. The `o` does not match. The walk ends with 1 letter matched out of 3, so the answer is 2.

The method reads each string once. It takes O(|s| + |t|) time and O(1) extra space.
