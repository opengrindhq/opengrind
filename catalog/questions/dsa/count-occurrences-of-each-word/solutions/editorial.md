## Rescan the words for each word

A word's copies can sit anywhere in the string. So when you meet a word, you can't know its count from that spot alone.

The simplest way is to go and look. First split the string into a list of words. For each word, read the whole list and count its copies. The same word comes up more than once, so report it only at its first place in the list.

The picture below runs this on the first example.

<figure data-figure="rescan"></figure>

It is correct, because each distinct word is compared with every word in the list and reported once. But every word costs a reading of the whole list. With `w` words that is about `w` × `w` comparisons, so the time is O(w²). The longest string can hold 50,000 words, which means 2.5 billion comparisons. The list takes O(n) space, where `n` is the length of the string.

Look at the last two steps. Each one read the whole list to find a count we already had.

## Keep one count for each word

We read the list again only because we forget what we read. So remember one number for each different word: how many copies we have read so far.

### First, get the words right

A word is a run of characters that are not spaces, so the splitting needs care. The picture below splits at every single space, on the test `double-spaces`. Watch the empty pieces.

<figure data-figure="split-every-space"></figure>

Two spaces in a row leave an empty piece between them, and so does a space at either end. Skip the empty pieces, or use a split that treats a run of spaces as one gap. A string with no words then gives an empty list, with no special case.

### Then count in one reading

Read the words once. A new word starts with a count of 1. A word that already has a count adds 1 to it. The picture below runs this on the first example again.

<figure data-figure="one-reading"></figure>

The counts live in a hash map, a table that finds the number stored for a word in about one step.

### Why it is correct

After each step, the counts are right for all the words read so far. The next word changes one count, its own, by exactly 1. So when the last word is read, the counts are right for the whole string.

### Leave the capitals alone

It is tempting to make the string lower case first, as many word counters do. Here that merges words that should stay apart. The picture below shows it on the test `mixed-case`.

<figure data-figure="lower-case"></figure>

### Cost

Splitting reads each character once. Storing or finding a word takes time in line with its length, and all the words together have at most `n` characters. So the time is O(n) on average.

The counts hold one entry for each distinct word. That is at most `n` characters in total, and so is the split text. The space is O(n).
