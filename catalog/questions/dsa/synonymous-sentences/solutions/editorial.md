## Extend every partial sentence, then dedupe and sort

With two words, two nested loops would do: one over the first word's options, one over the second's. But the sentence can have any number of words, so we can't know how many loops to write. Each word also has its own number of options.

### Look up a word's options

First we need to know what each word can become. The pairs come as one flat list, so searching it for every word is awkward. Read it once and keep a map from each word to its synonyms.

A swap works both ways, so each pair is noted twice. The picture below does this for the fourth example. Watch what `glad` collects, and what `happy` doesn't.

<figure data-figure="both-ways"></figure>

`happy` and `merry` are both paired with `glad`, but not with each other. So `happy` can't become `merry`. Following the chain that far is a common slip, and the test `chilly-pair` catches it.

A word's options are the word itself, then its synonyms. A word with no pair has one option: itself.

### Grow the sentences one word at a time

What a word can become doesn't depend on the words before it. So we don't need a loop for each word. We keep a list of every sentence built so far, and each new word extends all of them.

Start with one empty sentence. For each word, copy every sentence in the list once for each option, with that option on the end. After the last word, sort the list.

The picture below runs this on the same example. Each step fills one column. Watch the count: it is multiplied by the number of options.

<figure data-figure="grow"></figure>

Choosing one item from each of several lists, in every way, is called the Cartesian product. Many languages have a library call for it.

### Why nothing is missed or repeated

Take any sentence of the answer. Its first word names one line of the tree, its second word names the next, and so on. So it has a path, and we build every path. When a word's options are all different, two paths differ in at least one word, so they never spell the same sentence.

That only holds if the options are all different.

### Drop repeats from the options

A pair can be listed more than once. The picture below runs a version that keeps the repeat.

<figure data-figure="listed-twice"></figure>

Removing repeats from the finished list would fix the answer, but not the work. The test `repeated-pairs-long` lists one pair 8 times and has 8 words. With repeats kept, each word has 9 options, so the list grows to 9^8, about 43 million sentences. The answer has 256.

So drop the repeats from each word's options, before building. The code also puts the finished sentences through a set. With clean options that removes nothing; it is only a safeguard.

### Cost

Let `N` be the number of pairs, `M` the number of words in the sentence, and `R` the number of sentences returned. Words have at most 10 letters, so handling one word is constant work.

Reading the pairs takes O(N). The list never holds more than `R` sentences, and each of the `M` steps copies them, up to `M` words each: O(R × M²). Sorting compares whole sentences: O(R × M × log R). Together that is O(N + R × M² + R × M × log R) time.

The map and the sentences take O(N + R × M) space. The answer alone needs R × M of it, so most of that can't be avoided.
