## One key per word, kept when it changes

Each removal changes which words stand side by side. So it looks as if we must sweep the list again and again.

That works, and it is the plain way. Compare each word with the word directly before it, remove the first match, and start again from the top. Stop when a whole sweep finds nothing. A removal can force another full sweep, so 100 words can take about 2,500 comparisons. The limits are small enough to allow that. But most sweeps only check the same pairs again.

What does a removal really change? When eat is removed after tea, the next word is compared with tea instead. But tea and eat are anagrams, so whatever matches one matches the other. **A removal never changes a later comparison, so one pass is enough.**

Now the comparison itself. Anagrams differ only in the order of their letters. Sort the letters and the order is gone: tea, eat and ate all become aet. We call that string the word's key. Two words are anagrams exactly when their keys are equal.

The first word always stays. For each later word:

1. Sort its letters to get its key.
2. If the key equals the last key, the key of the last word kept, remove the word.
3. If not, keep the word, and its key becomes the last key.

The picture below walks the first example. Watch the last key row: it shows the key each word is compared with. A kept word's key appears there at the next step.

<figure data-figure="runs"></figure>

### Why it is correct

Call neighbouring words with equal keys a run. The first word of a run has a different key from the word before it, so it is never removed. Every other word in the run has an anagram directly before it, so in the end it goes. The order of the removals makes no difference. One word stays for each run, and that is what the pass keeps.

### Two near misses

It is tempting to remove a word when any earlier word is its anagram. The next picture tries that on `["ab", "cd", "ba"]`.

<figure data-figure="far-back"></figure>

Only the word directly before counts. The same key can come back later and start a new run.

The other slip is to compare every word with the first one. The last picture tries it on `["ab", "ba", "cd", "dc"]`.

<figure data-figure="first-only"></figure>

The key must also hold every copy of a letter. The words aaaa and aaa use the same letter, but they are not anagrams. Sorting keeps all the copies, so their keys differ.

### Cost

Sorting a word of `L` letters takes O(L log L), and each of the `n` words is sorted once. That is O(n × L log L) time. The words kept take O(n × L) space at most. Only two keys are held at a time.

With 100 words, one pass makes 99 comparisons.
