## Count each word across both sentences

One sentence alone can't tell you that a word is uncommon. A second copy may be in the same sentence, or in the other one.

The direct way takes each word and reads both sentences from start to end, looking for another copy. It is correct. But 200 characters can hold 100 words, so two full sentences make 200 reads of 200 words. That is 40,000 comparisons, and a word that repeats is searched for again each time.

### Each sentence alone is not enough

It is tempting to handle one sentence at a time, and keep the words that are there once. The picture below does that with the fourth example, `sun moon sun star` and `star rain`. Watch what happens to `star`.

<figure data-figure="each-alone"></figure>

`sun` was easy to rule out, because both copies are in one sentence. `star` has one copy in each, so neither sentence shows the repeat.

### One count for both

The rule is about the two sentences together, so the count should be too. Join them into one list of words, and read it once. For each word, write down how often it has appeared so far.

A hash map holds these counts. It is a table that goes straight from a word to its number, without a search. A new word starts at one, and a repeated word goes up by one.

Watch the map in the picture below. `sun` and `star` now both reach two, in the same way.

<figure data-figure="count-both"></figure>

A word with a count of one may still get a second copy later. So wait until every word is read, then go through the map and keep the ones.

<figure data-figure="keep-ones"></figure>

### Why it is correct

When the reading ends, each number is the word's total over both sentences. Keeping the words with a one is the rule in the question, word for word.

No uncommon word is missed, because every word of both sentences has an entry. None is returned twice, because each different word has only one entry.

### The traps

- Judging each sentence alone fails on `one-sided-trap`, where `x` is once in each.
- Turning each sentence into a set and keeping what isn't in both loses the repeats. On `repeated-in-one` it returns `dog`, which `s1` has twice.
- Joining the sentences without a space glues two words into one. On `only-first-trap`, `a` and `b` become `ab`.
- Searching the text for a word also finds it inside longer words. On `substring-trap`, `cat` is found again in `concatenate`.

### Cost

Let `n` and `m` be the lengths of the two sentences. Splitting them reads every letter once. Counting reads each word once more, and a map step takes time in line with the word's length, on average. The last pass visits each different word once. That is O(n + m) time.

If no word repeats, the list and the map both hold every word, so the space is O(n + m).
