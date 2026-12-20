## Sort both words and compare

Listen and silent hold most of their letters in different places. What they share is which letters they use, and how many of each. The order is in the way.

So take the order away. Sorting puts a word's letters in alphabet order. It keeps every letter and only moves them. Two words with the same letters, as many of each, sort to the same string.

1. If the words have different lengths, they can't match: return false.
2. Sort each word's letters into a copy.
3. Read the two sorted copies side by side. At the first position where they differ, return false.
4. If every position matched, return true.

The picture below runs this on the first example. Each letter has its own colour. Watch the two sorted rows: the colours line up, position by position.

<figure data-figure="sorted"></figure>

### Why it is correct

Sorting only moves letters, so equal sorted copies mean the same letters, as many of each. And two anagrams sort to the same string, since sorting sees only the letters.

A difference ends the check at once. Up to that position the copies agree. Say one copy holds the smaller letter here. The other copy's letters from here on are all bigger, so the word with the smaller letter has more copies of it.

### Cost

For words of `n` letters, sorting takes O(n log n) time and reading the copies O(n). The sorted copies take O(n) space. It puts every letter in order, which the question never asks for.

## One tally per letter

We only need how many of each letter a word has. The letters are lowercase, so there are just 26 to keep track of.

Keep 26 counts in a list called `tally`, all starting at zero. Each letter has its own slot: its place in the alphabet, `a` first and `z` last.

1. For each letter of `s`, add one to its count.
2. For each letter of `t`, take one away.
3. The words match exactly when every count is back at zero.

The picture below runs this on the first example. A blue count is a letter `s` has more of so far. Watch the counts climb as `s` is read, then fall back as `t` uses the same letters.

<figure data-figure="tally"></figure>

### Why it is correct

At the end, each letter's count is how many times `s` uses it, minus how many times `t` does. Every count is zero exactly when both words use every letter equally often. That is what an anagram is.

Words of different lengths need no check of their own. Some letter is used more often by the longer word, so its count can't end at zero.

### The trap: which letters, not how many

It is tempting to compare only which letters each word uses. The next picture puts each word's letters in a set, which keeps one copy of each. It runs on `aabbbc` and `abbccc`.

<figure data-figure="letter-set"></figure>

Both sets hold a, b and c, so this says true. But `s` has two a's and `t` has one. The set threw away the very thing that decides the answer.

The counts keep it. Here is the tally on the same two words.

<figure data-figure="tally-counts"></figure>

The count for a ends above zero and the count for c below it, so the answer is false.

### Cost

Each letter of `s` and of `t` is read once, so the time is O(n + m) for words of `n` and `m` letters. The counts take a fixed 26 slots, so the extra space is O(1). Keeping a count for each kind of item like this is called counting frequencies.
