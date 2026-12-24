## Try every place to cut

We have to cut `target` into pieces, and each piece must be a subsequence of `source`. The hard part is where to cut. A piece can often stop at several places.

The careful way is to try them all. For every box of `target`, work out the fewest pieces that spell the letters from there to the end. Call that the box's count.

One walk through `source` finds every piece that can begin at a box. Whenever the walk takes a letter, the piece could stop there. What is left then has a count of its own. Add one to the smallest such count.

A piece only moves forward, so we fill the counts from right to left. The picture below does this for the second example, `source = "aab"` and `target = "aabab"`. Watch the row of counts.

<figure data-figure="every-cut"></figure>

A letter that `source` lacks leaves its box with no way to be spelled. If the first box ends that way, the answer is `-1`.

Write `n` for the length of `source` and `m` for the length of `target`. There is one walk of `n` letters for each of the `m` boxes, so this takes O(n · m) time. The counts take O(m) space.

## Greedy passes over source

Look at the finished counts: 2, 2, 2, 1, 1, 0. From left to right they never go up. This is always so. Take any plan for the letters from one box on, and drop its first letter. The plan still works, and it spells the letters from the next box on.

So a shorter rest never needs more pieces than a longer one. That settles where to cut: **take as many letters as one walk can.** Stopping earlier only leaves more to spell.

Now the counts aren't needed. Walk through `source` and take each letter that `target` needs next. When `source` runs out, start again from its front, and add one to the number of walks. Taking the most you can at every step is called a greedy approach.

The picture below runs it on the same example. Its grid holds the same pieces as before. Watch how many are crossed out without being tried.

<figure data-figure="walks"></figure>

### The traps

Check first that every letter of `target` is somewhere in `source`. On `source = "mno"` and `target = "mnq"`, the second walk looks for `q` and takes nothing. So does every walk after it, and the loop never ends.

One walk is not always enough. On `source = "abc"` and `target = "cba"`, a single walk takes only `c`. The answer is 3, not `-1`.

Count a walk when it starts, not when it gets to the end of `source`. On `source = "abc"` and `target = "ab"`, a walk that stops as soon as `target` is used up never sees `c`. It still made a piece, so the answer is 1.

### Cost

There is one walk of `n` letters for each piece in the answer. Every walk takes at least one letter, so there are at most `m` walks. That is O(n · m) time, about a million steps at the largest sizes.

The worst case is no better than before. But most inputs need far fewer walks than `target` has letters. Apart from a set of at most 26 letters, we store only a few numbers, so it is O(1) space.
