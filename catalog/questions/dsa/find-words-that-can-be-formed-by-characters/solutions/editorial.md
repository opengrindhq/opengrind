## Remove letters one at a time

Finding a word's letters in `chars` is easy. The hard part is that each letter of `chars` works only once in a word, yet all of them come back for the next word.

The simplest way is to act it out. Copy `chars` into a pool. For each letter of the word, take one matching letter out of the pool.

1. If a letter has no copy left in the pool, the word can't be spelled. Move on to the next word.
2. If every letter found a copy, add the word's length to the total.
3. Start the next word with a new pool.

The picture below runs this on the fourth example. Watch the pool shrink as a word uses it, then fill up again when a new word starts.

<figure data-figure="pool"></figure>

It is correct because a letter leaves the pool when it is used, so no copy serves twice.

### Cost

Take `W` words of at most `L` letters, and `C` letters in `chars`. Every letter of every word may search the whole pool, so the time is O(W × L × C). At the limits that is about 10 million steps, which still passes. The pool takes O(C) space.

The waste is in the searching. It finds one exact copy of a letter, when any copy would do.

## Count the letters once

Which copy a word takes never matters. Only how many copies there are does. So count how many of each letter `chars` has, once, before reading any word.

<figure data-figure="tally"></figure>

Now count the letters of a word the same way. The word can be spelled exactly when no letter is needed more often than `chars` has it.

The picture below checks the four words. Each word gets a row, under the row for `chars`. Watch for a count that is above the one in the top row.

<figure data-figure="compare"></figure>

### Why it is correct

If a word needs more copies of a letter than `chars` has, some copy would have to work twice. That isn't allowed, so the word fails.

If no letter is short, give each letter of the word a copy of its own. There are enough of every kind, so the word is spelled. Letters left over do no harm.

Checking a word only reads the counts of `chars`. Nothing is used up, so the next word sees the same counts.

### The trap: is it there, or are there enough?

It is tempting to ask only whether each letter of the word appears in `chars`. The next picture does that on the same words.

<figure data-figure="only-appears"></figure>

It accepts `noon`, because it finds the same n twice. It returns 9, and the answer is 5. The counts catch this: `noon` needs two n's and `chars` has one.

### Cost

Each letter of `chars` and of the words is read once. Comparing a word's counts takes at most 26 checks. So the time is O(C + T), where `T` is the total length of the words. There are at most 26 counts for `chars` and 26 for the current word, so the extra space is O(1).

Keeping how many there are of each kind of item is called frequency counting. It fits whenever the order of the items doesn't matter, only how many there are.
