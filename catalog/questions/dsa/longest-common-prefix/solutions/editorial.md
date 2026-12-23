## Shrink the first word until every word starts with it

Two words are easy to compare. The hard part is that every word has a say, and any one of them can shorten the answer.

The answer has to be the start of the first word. So take the whole first word as the candidate, and let each other word cut it down. While a word doesn't start with the candidate, cut one letter off the end.

The picture below runs this on `["planet", "plane", "plaza", "plan"]`. Watch the first row lose its letters.

<figure data-figure="shrink"></figure>

Cutting never spoils the words already checked. A word that starts with `plane` also starts with `pla`. And a letter is cut only when some word can't start with the candidate that has it. So what is left is shared by every word, and nothing longer is.

This is correct, but it repeats work. After every cut, the check starts again from the first letter of the word. It can also check a hundred long words, only to meet an empty one at the end.

For `n` words of at most `m` letters, there are at most `n` checks that pass and `m` cuts. Each costs up to `m` steps, so the time is O(n × m + m²). The candidate takes O(m) space.

## Walk the columns and stop at the first mismatch

Write the words one under another, so letters in the same position form a column. A shared start is then a run of columns, counted from the left, where all the letters agree.

So read down one column at a time. If every word has the same letter there, that letter is in the answer. The first column that fails ends the search, because every longer answer would have to include it. This is often called vertical scanning.

The picture below reads the same four words. Watch the last step: `plaza` breaks the column, and the letters crossed out are never read.

<figure data-figure="columns"></figure>

If no column fails, the scan runs out of letters in the first word. Then every word starts with the whole first word, and that is the answer.

### A word that ends early

A column can fail in two ways. A word may have a different letter, or it may have no letter there at all. The picture below shows the second way, on `["abcd", "abcx", "ab"]`.

<figure data-figure="short-word"></figure>

This is also why the first two words aren't enough. They share `abc`, but the third word ends after `ab`.

So check the word's length before reading its letter. In some languages, reading past the end is an error. An empty word fails at column 0, so the answer is empty.

### Why nothing longer is missed

Every column before the failed one matched in every word, so those letters are shared. Any longer start would include the failed column, where two words disagree or one has ended. A match further right can't help, because a shared start has no gaps.

### Cost

Each letter of each word is checked against the first word's letter at most once, so the time is O(S), where `S` is the number of letters in all the words. An early mismatch makes it much less. Beyond the answer itself, the scan keeps only two positions and a letter, so it is O(1) extra space.
