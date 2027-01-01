## Try every letter for each pair

The task asks for two things at once: few changes, and a result early in dictionary order. It isn't clear yet how one affects the other.

Start with what a palindrome needs. The first letter must equal the last, the second must equal the one before the last, and so on. So the letters form pairs at mirrored places. With an odd length, the middle letter mirrors itself and has no partner.

No letter belongs to two pairs. So we can settle each pair on its own.

The simplest way is to try the whole alphabet on a pair. For each letter, count the changes needed to turn both places into it. Keep the letter with the fewest changes. If two letters tie, keep the one that comes first.

The picture below runs this on `teacher`. Watch for the numbers below 2: they belong to the cheap letters.

<figure data-figure="every-letter"></figure>

This is correct, because every letter gets its chance on every pair. It tries 26 letters for each of the `n / 2` pairs, so the time is O(26 n). The list of letters we change takes O(n) space.

It is fast enough for 1,000 letters. But nearly every number in the picture is 2, so most of that work tells us nothing.

## Fix each mismatched pair from the ends in

The numbers show that only the pair's own two letters can be cheap. That leaves three facts:

- A pair that already matches needs no change.
- A pair that differs needs at least one change. Copying one of its letters onto the other is exactly one.
- Any third letter must replace both, which is two changes.

So for a pair that differs, the choice is between its own two letters. Both cost one change, and the smaller letter gives the smaller string. No counting is needed.

Put `i` on the first letter and `j` on the last. Settle that pair, then move both inward until they meet or cross. This is called two pointers.

The picture below walks `teacher` again. Blue letters are the ones we changed.

<figure data-figure="pair-walk"></figure>

### Why the result is the smallest

The fewest changes is one for each pair that differs, and we make exactly that many. Every palindrome with that few changes keeps one of the two letters in each of those pairs.

Take any other such palindrome, and look at the first place where it differs from ours. That place is in the left half, and there we hold the smaller letter. So ours comes first.

### The near misses

It is tempting to copy the left half over the right half. The number of changes is right, but the left letter may be the larger one. The picture below shows it going wrong.

<figure data-figure="keep-left"></figure>

The smallest case is `ba`: the answer is `aa`, and this idea returns `bb`.

Another tempting idea is to turn every pair that differs into two `a`s. On `zyxwv` that gives `aaxaa`, which is smaller than the answer `vwxwv`. But it makes four changes where two are enough. Dictionary order only decides between results with the fewest changes.

### Cost

Each pass settles one pair, so there are `n / 2` passes of constant work. The time is O(n). Strings in most languages can't be edited in place, so we work on a list of `n` letters: O(n) space.
