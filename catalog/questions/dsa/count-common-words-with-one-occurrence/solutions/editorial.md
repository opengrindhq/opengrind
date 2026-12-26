## Read each list once, then check each word

It is easy to see that a word is in both lists. The hard part is being sure it isn't there twice.

The direct way takes each word of `words1` and reads both lists from start to end, counting that word. If it finds one in each, the word counts. It is correct, but it reads the same words again and again. With 1000 words in each list, each word needs 2000 comparisons, which is 2 million in all.

### Remember what you read

Every word makes us read the same lists again. So read each list once, and write down how often each word appears.

A hash map does this. It is a table that goes straight from a word to a number, without a search. For each word you read, add one to its number. A word seen for the first time starts at one.

The picture below reads `words1` this way. Watch what happens when `apple` comes back.

<figure data-figure="read-once"></figure>

Then `words2` gets a map of its own. Now go through the different words of `words1`, and look each one up in both maps. The next picture does this. Watch why `apple` and `fig` are left out.

<figure data-figure="check-words"></figure>

`apple` fails because of `words1`, and `fig` because of `words2`. One list alone could not have ruled out both.

A word may also be missing from `words2`, like `fork` in the second example. It has no entry there, so treat its number as 0. That is not one, so `fork` doesn't count.

### Why it is correct

After a list is read, its map holds the exact number of times each word appears. So checking for one in both maps is the rule in the question, word for word.

Nothing is missed, because a word that counts must be in `words1`. Nothing is counted twice, because each word has a single entry in the map, however often it repeats.

### The traps

It is tempting to ask only whether `words2` has the word. The picture below does that on the same two lists.

<figure data-figure="only-there"></figure>

The test `repeat-in-second` catches this too. Turning both lists into sets is worse, because repeats in `words1` are lost as well. The test `repeat-in-first` catches that one.

Another trap is to put both lists in one map and look for a two. In the first example, `red` appears twice in `words1` and never in `words2`. It also gets a two, so the code returns 2 when the answer is 1.

### Cost

Let `n` and `m` be the lengths of the two lists. Each word is read once and put in a map, which takes constant time on average, since a word has at most 30 letters. Then each different word of `words1` is looked up once. That is O(n + m) time.

If no word repeats, the maps hold every word of both lists, so the space is O(n + m). That memory is what we pay to go from 2 million comparisons to a few thousand steps.
