## Compare each pair

Every word we keep must have enough letters for every word in `words2`. Checking one word against one other is easy: count the letters of both and compare. The hard part is how many pairs there are.

The simplest way checks them all. Take a word from `words1`, count its letters, and go through `words2` until one word asks for more than it has. If none does, keep it.

The picture below runs this on the fourth example. Each step fills one row of the grid of pairs.

<figure data-figure="every-pair"></figure>

It is correct, because a word is kept only after passing every check. But a word we keep costs a check for each word in `words2`. With 10,000 words in each list, that can reach 100 million checks.

For `N` words in `words1`, `M` words in `words2` and at most `L` letters in a word, the time is O(N M L). The space is O(L), for the counts of two words.

## Merge the requirements

Look at one letter at a time. In the example, `on` asks for one `o`, `oo` asks for two, and `mo` asks for one. A word with two `o`'s has enough for all three, because each check is made separately and the same two can be used again.

So for each letter, only the largest count matters. Keep those largest counts in one row, `need`. The picture below builds it from `words2`. Watch the `o` column when `mo` arrives.

<figure data-figure="fold"></figure>

Now `need` can stand in for the whole second list. Count each word of `words1` once and compare it with `need`, letter by letter. The next picture does that.

<figure data-figure="one-check"></figure>

The grid of pairs has a column for each word in `words2`. Here one row of numbers takes the place of all those columns.

### Why it is correct

If a word reaches `need` for every letter, it has at least as many copies as any word in `words2` asks for. So it passes every pair check. If it falls short on some letter, then the word that set that number in `need` is not a part of it. So we drop exactly the words the pair checks would drop.

### Why not add the counts

It is tempting to add up the counts of all the words in `words2`. The picture below shows what goes wrong.

<figure data-figure="added-up"></figure>

A sum would be right if each word in `words2` used up the letters it needs. Nothing is used up here. On `words1 = ["ab", "abb", "ba"]` and `words2 = ["ab", "b"]`, the sum asks for two `b`'s and keeps only `abb`. All three words belong in the answer.

The opposite mistake is to check only that each letter is present. With `words2 = ["cc"]`, that keeps `abc`, which has just one `c`.

### Cost

Each word in either list is counted once, which takes up to `L` steps. Then its 26 counts are compared with `need`. That is O((N + M) (L + 26)) time.

The space is O(26): three rows of 26 counts, however long the lists are. The answer itself is not counted.
