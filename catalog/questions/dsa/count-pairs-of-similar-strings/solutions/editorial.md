## Compare every pair

The words are short, but they hide the thing we compare. `pool`, `loop` and `plop` look different, yet all three use only l, o and p.

So first we need a form where repeats and order are gone. Write each letter of the word once, in alphabetical order. `pool` becomes `lop`, and so does `plop`. Two words are similar exactly when these forms are equal.

Now the simplest way is to test every pair of positions. The picture below does that on example 4. Each cell of the triangle is one pair, and each step settles one cell.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped and none is counted twice: `j` always starts after `i`. The code works out the letters of the second word again for each pair. With `n` words of at most `L` letters, that is O(n² · L) time. It needs O(1) extra space, since a form never holds more than 26 letters.

With 100 words that is 4,950 pairs, which still runs in time. But the work grows with the square of the list, and most of the comparisons find nothing.

## Count words by their set of letters

A word doesn't need to be compared with each earlier word. It only needs to know how many of them use the same letters.

So keep a table that counts the words so far. Its key, the thing we look up, is the letters a word uses. Its value is how many words have used exactly those letters. This kind of table is called a hash map: finding a key takes about the same time however many keys there are.

For each word, look up its letters. If the table says 2, the word makes 2 new pairs, one with each of those earlier words. Add 2 to the answer, then count this word too.

The picture below runs this on the same words. Watch the triangle: each lookup now settles a whole column, not one cell. `plop` comes last and finds a count of 2, so it adds both of its pairs at once.

<figure data-figure="lookup"></figure>

### The key in code

Python writes the key as text, such as `lop`. The other three languages pack it into one integer, with one bit for each letter from a to z. A bit is on when the word uses that letter. Setting a bit twice changes nothing, so repeats vanish, and order never mattered. An integer that stores a set this way is called a bitmask.

### Why nothing is missed

Every pair has a later word. When that word is read, the earlier one is already in the table, so the pair is counted then, and only then. The lookup comes before the word is counted, so no word pairs with itself.

A tempting key is the word's letters in alphabetical order with the repeats kept. That finds words that are rearrangements of each other, which is a stricter rule. On `["aa", "a"]` the keys are `aa` and `a`, so it returns 0, but the answer is 1.

### Cost

Each letter of each word is read once, and each word does one lookup and one update. That is O(total length) time. The table holds at most one key for each word, so it takes O(n) space.
