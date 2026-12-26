## Compare from both ends

A turn can take so many different sets of letters that it's hard to know which one to pick.

### Try every choice

The direct way tries them all. For each turn, list every subsequence that is a palindrome, remove it, and solve what is left. Keep the smallest count of turns.

That is far too slow. Each letter is either taken or not. So with 20 letters there are over a million sets to test for the first turn alone. Each extra letter doubles that.

### Two turns are always enough

A subsequence doesn't have to be side by side. So one turn can take every copy of a letter, wherever the copies stand. Copies of one letter always read the same both ways.

The string has only two kinds of letter. The picture below empties `aabba`, one kind at a time.

<figure data-figure="what-a-turn-takes"></figure>

This works on any string of `a` and `b`, so the answer is never more than 2. The string is never empty, so it is never less than 1 either. All that search comes down to one question: can a single turn do it?

### When one turn is enough

A single turn must take every letter. The subsequence it removes is then `s` itself, so `s` must be a palindrome. If it is, the answer is 1. If not, the answer is 2.

To check, compare the first letter with the last, then the next pair in, and so on. Put `left` on the first letter and `right` on the last, and move both in after each match. This is called two pointers.

The picture below checks `aabaa`. Watch the green pairs close in on the middle.

<figure data-figure="matched"></figure>

The next picture goes back to `aabba`. Its ends match, but the pair inside them doesn't.

<figure data-figure="differs"></figure>

One pair that differs is enough to stop, because no other pair can repair it.

### Two near misses

- **Checking only the ends.** It gives 1 for `aabba`, as if the green pair in the last picture settled it. The answer is 2.
- **Counting the different letters.** It gives 2 for `abba`, because both letters are there. But one turn can take both kinds, as the picture below shows. The answer is 1.

<figure data-figure="no-middle"></figure>

A string of one letter needs no special case. `left` and `right` start on the same letter, so there is no pair to compare, and the answer is 1.

### Cost

Each pair is compared at most once, so there are at most `n / 2` comparisons. The time is O(n). Only two positions are stored, so the space is O(1).
