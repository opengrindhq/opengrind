## Clean, then compare with the reverse

A palindrome is easy to check when the string is clean. This one isn't: spaces, punctuation and capitals get in the way.

So clean it first. Read the string once, and copy only the letters and digits, in lower case. Then reverse the copy. If the two are equal, the answer is `true`.

The picture below does this on `3--Pop3!`. Watch the copy grow, and see which characters never reach it. At the last step, the copy and its reverse are the same in every place.

<figure data-figure="clean-copy"></figure>

It is correct, because it does exactly what the question says. Two slips are common:

- **Keeping only letters.** Digits count too. On `3x`, a letters-only copy is `x`, which looks like a palindrome. The right answer is `false`.
- **Removing nothing.** On `Ab, bA`, the comma and the space land in different places once reversed. The answer should still be `true`.

Reading, copying and reversing each take one pass, so the time is O(n). The copy and its reverse can each be as long as the string, so the space is O(n). For 200,000 characters that is up to 400,000 more, built for one yes or no.

## Compare from both ends

What does the comparison with the reverse really check? The first character against the last, the second against the second from the end, and so on. Each character has one partner.

Those partners are already in the string. Cross out what doesn't count, and the cleaned text is there, in order.

<figure data-figure="partners"></figure>

So compare the partners where they stand, and build nothing. Put `left` on the first character and `right` on the last. At each step, do one of these:

1. If `left` is on a character that doesn't count, move `left` in by one.
2. Otherwise, if `right` is on one, move `right` in by one.
3. Otherwise both count. If they differ, ignoring case, return `false`. If they match, move both in.

When the two meet or cross, no pair is left to check, so return `true`. Moving two positions toward each other like this is called two pointers.

In the picture below, watch the end that doesn't move. When one end crosses out a symbol, the other waits for its partner.

<figure data-figure="close-in"></figure>

There the ends meet on the middle character. An even number of characters has no middle, so the ends cross instead, as the next picture shows.

<figure data-figure="even"></figure>

### Why the pairs are the right ones

Everything outside `left` and `right` is crossed out or matched. Matches use up one character from each end. So when both ends stand on characters that count, they are equally deep in the cleaned text. That makes them partners.

This is why a skip moves one end only. The other end may be on a letter that nothing has been compared with yet.

### Why one difference is enough

Two partners that differ can't be repaired by any other pair. So the walk returns `false` at the first one, with the rest unread.

The picture below runs `3-Pops3`. Watch the `s`: it waits while `left` skips the dash, and then it differs from `P`.

<figure data-figure="mismatch"></figure>

If both ends had moved past the dash, the `s` would never be compared. What was left, `Pop`, would pass, and the answer would wrongly be `true`.

### Cost

Every step moves at least one end inward or stops, and the ends never move back. So there are at most `n` steps, and the time is O(n). Only two positions are stored, so the space is O(1).

### Only punctuation

This needs no special case. `left` skips until it meets `right`, as the third example shows below, and the answer is `true`.

<figure data-figure="nothing-counts"></figure>
