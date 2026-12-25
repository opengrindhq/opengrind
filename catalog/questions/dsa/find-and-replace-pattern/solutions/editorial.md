## Compare every pair of positions

No single letter can tell you whether a word fits. Any letter may become any other. A word fails only because two of its positions disagree with the pattern.

So take any two positions. If the pattern has the same letter at both, the word must too. If the pattern has different letters there, so must the word. The questions "same in the pattern?" and "same in the word?" must get the same answer.

The picture below asks them for `pattern = "abba"` and three words. Watch where a red cell ends a word's row.

<figure data-figure="every-pair"></figure>

This is correct because each broken rule shows up in some pair. A letter that becomes two letters is one kind of red pair. Two letters that become one is the other.

A word of 20 letters has 190 pairs, so 50 words need at most 9,500 comparisons. That is O(words × length²) time, which is fine at these limits. Apart from the answer, it needs O(1) space.

Still, most of those comparisons ask again about letters we have already met. We can write down what we learned instead.

## Keep two maps, one each way

A map stores a value for a key, and finds it again in one lookup. Keep one from each pattern letter to the word letter it became. When a pattern letter comes back, look it up. It must meet the same letter again.

### One map is not enough

The picture below runs that single map on the same three words, one word at a step. Watch the last word, `zzzz`.

<figure data-figure="one-way"></figure>

It rightly refuses `eggs`, but it also keeps `zzzz`. Both `a` and `b` became `z`, and neither ever changed its partner. To notice, we need the opposite question: which pattern letter did this `z` come from?

### A map for each direction

So keep a second map, from each word letter back to its pattern letter. Read the word and the pattern together, one position at a time. A letter with no entry gets one. Then both maps must agree with the pair in front of you.

If either disagrees, the word is out, and we stop reading it. If the word ends with no clash, keep it. Then start the next word with two empty maps.

<figure data-figure="two-way"></figure>

Each map catches a word the other one misses. The first map refuses `eggs`, where `a` became `e` and then meets `s`. The second refuses `zzzz`, where `z` already came from `a`.

### Why it is correct

There are only two ways to break a renaming. One pattern letter becomes two letters, or two pattern letters become one. The first map catches one and the second catches the other. If neither objects, the first map is the renaming.

Counting different letters is not enough. The pattern `abb` and the word `xyx` both have two different letters. But the repeat is in another place, so the word doesn't match.

The maps must be new for each word. A renaming that worked for `cat` says nothing about `tot`.

### Cost

Each position takes a few lookups, so the time is O(words × length). That is at most 1,000 positions here. Each map has at most one entry for each letter of the alphabet. So apart from the answer, the space is O(k) for an alphabet of `k` letters, and `k` is 26 here.
