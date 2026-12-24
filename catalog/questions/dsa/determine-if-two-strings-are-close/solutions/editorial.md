## Count the letters, then compare the sorted counts

There are two kinds of move, in any order, with no limit on how many. Trying them all is hopeless: a word of 10 different letters can already be arranged in more than 3 million ways.

So don't look for the moves. Ask what they can never change.

**Swapping two positions** changes the order and nothing else. With enough swaps, a word can be put in any order we like. So all that matters is which letters a word has, and how often each one appears.

**Exchanging two letters everywhere** renames them. The picture below uses one move of each kind to turn `xyyz` into `zzxy`. Each letter gets a row of boxes, one for each time it appears. Watch the rows: two names beside them trade, but no row gets longer or shorter.

<figure data-figure="exchange"></figure>

An exchange moves a count from one letter to another. It never makes a new count. It also needs both letters in the word already, so it never brings in a new letter.

That leaves two checks:

1. Both words use the same letters.
2. Both words have the same counts, whichever letter owns each one. Sort the counts of each word, and the two lists must be equal.

The picture below runs both checks on the second example. Watch y and z: their counts differ between the words, yet every pair of sorted counts is equal.

<figure data-figure="compare"></figure>

### Why two checks are enough

No move changes the letters or the list of counts. So if either check fails, the words can't be close.

If both pass, we can always get there. Take the letters one at a time. If a letter has the wrong count, some letter not yet settled holds the right one. Exchange the two, and this letter is settled for good. Once every letter has its count, swaps put the letters in order.

### Why both checks are needed

The words `aab` and `bbc` have the same counts. The picture below shows why they still fail.

<figure data-figure="letters-differ"></figure>

The words `aabb` and `abbb` have the same letters. This time the counts stop them.

<figure data-figure="counts-differ"></figure>

There is a third trap: asking each letter to keep its own count. That is the test for anagrams, words that differ only in order. It forbids the exchange, so it says false for `aabbc` and `abbcc`. Exchange a and c in the first, and swaps finish the job: the answer is true.

### Cost

Counting reads each letter once. That is O(n + m) time for words of `n` and `m` letters. Each word has at most 26 different letters, so checking the letters and sorting the counts takes constant time.

Space is O(1): at most 26 counts for each word. The Python code counts in a dictionary. The other three use an array of 26 slots, one for each letter, where a missing letter counts 0. Once the letters match, both words have equally many zeros, so sorting puts them in the same places.
