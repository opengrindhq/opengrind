## Scan every word for each phrase word

Writing out every way to build a phrase is hopeless. A phrase has up to 10 words, and each may match thousands of entries.

We only need the number of ways, so count the choices for one phrase word at a time. Go through the whole `words` list and count the entries that are anagrams of it. To compare two words, sort the letters of both and see if the results are equal.

The picture below does this on the second example. Watch the first two rows.

<figure data-figure="scan"></figure>

The choices for different phrase words don't affect each other. So any choice for the first word goes with any choice for the second, and the counts multiply. The next picture lays out all the ways to build the first phrase.

<figure data-figure="combine"></figure>

A third word would repeat that whole grid once for each of its choices. That is one more multiplication. A phrase word with no match multiplies by 0, which is right: the phrase can't be built.

Different phrases are separate jobs, so their ways add.

The scan is correct but slow. With 100,000 entries and up to 100,000 phrase words, it makes 10 billion comparisons. It takes O(M × N × L log L) time, for M phrase words, N entries and words of up to L letters. It keeps only the letters being sorted, so O(L) space.

## Group words by their sorted letters

The first two rows of the scan were the same, because `ab` and `ba` use the same letters. A row depends only on the letters, never on their order.

So give every word a key: its letters in sorted order. Two words are anagrams exactly when their keys are equal. Then one pass over `words` can count how many entries share each key, in a hash map from key to count.

The picture below builds that table for the first example.

<figure data-figure="count-keys"></figure>

Now each phrase word needs one lookup. Its number of choices is the count under its key, or 0 if the key isn't there. Watch the ways so far multiply within a phrase and start again at 1 for the next.

<figure data-figure="multiply"></figure>

### Why it's correct

Every anagram of a phrase word has the same key, and nothing else has it. So the count under that key is exactly the number of matches the scan would find. Multiplying within a phrase and adding across phrases is unchanged.

Count entries, not different words. On `words = ["ab", "ab", "ab"]` with the phrases `["ab"]` and `["ba"]`, each phrase has 3 ways, so the answer is 6. Keeping each word once per key gives 2.

The key must keep every copy of a letter. `aab` and `abb` use the same two letters but are not anagrams, and their keys differ.

Take the remainder after every multiplication. Ten words with 100,000 choices each make 10⁵⁰ ways, far past a 64-bit integer. Reducing at each step doesn't change the final remainder.

### Cost

Each word, in the list or in a phrase, is sorted once, for O(L log L) work. That gives O((N + M) × L log L) time. Words have at most 10 letters, so this grows in step with the input. The table holds at most one key per entry, so it takes O(N × L) space.
