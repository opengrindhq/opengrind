## Match each letter against the other words

Finding the letters that every word has is easy. The hard part is how many times each one goes in the answer.

Take the fourth example: `noon`, `spoon` and `onion`. The first word has two `n`'s, but `spoon` has only one. So the second `n` of `noon` has nothing to pair with.

The simplest way does that pairing by hand. Take the letters of the first word one at a time. If every other word still has an unused copy, take one copy out of each and add the letter to the answer. If any word has none, skip the letter and take nothing out.

The picture below runs this on the example. Watch what happens to the second `n`.

<figure data-figure="match"></figure>

It is correct because each copy in the answer uses up its own copy in every word. A letter stops being added when some word runs out of it.

The slow part is the searching. With `m` words of up to `L` letters, each letter of the first word may read every letter of every other word. That is O(m·L²) time. The unused letters are copies of the words, so the space is O(m·L).

## Count each word, keep the smallest count per letter

In the first approach, a letter stopped when one word ran out of it. So where the copies sit never matters. Only the word with the fewest copies does.

That means we can count instead of search. Count the letters of the first word and keep those counts in a row, `least`. Then count each other word. For every letter, keep the smaller of the two numbers.

The picture below does this on the same three words. Watch the `n` column: `spoon` lowers it, and `onion` can't raise it again. Once all the words are read, each letter is written out as many times as `least` says.

<figure data-figure="fewest"></figure>

This is called frequency counting: replacing the letters by how many there are of each.

### Why it is correct

Suppose `least` holds 2 for a letter. Some word has exactly two copies, so the answer can't have a third. Every other word has two or more, so two copies are always there. The answer therefore has exactly two.

The row must start from the first word's counts. If it starts at zero, the smaller number is always zero and the answer is always empty.

### Why not a set

Common letters sound like a job for a set, which holds each letter once. The picture below keeps the letters that the words share.

<figure data-figure="only-once"></figure>

The set finds the right letters, but it can't count them. It fails the same way on `book`, `look` and `cook`, where the answer needs both `o`'s.

Another shortcut compares only the first and last word. On `abcx`, `xyz` and `abcy` that returns `a`, `b` and `c`. The middle word has none of them, so the answer is empty.

### Cost

Let `S` be the total number of letters in all the words. Counting reads each letter once. Each word also needs 26 comparisons, one for each letter of the alphabet. That is O(S + 26·m) time.

The space is O(26): `least` and the counts of the word being read, however long the words are. The answer itself is not counted.
