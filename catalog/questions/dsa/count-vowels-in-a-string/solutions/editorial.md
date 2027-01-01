## One walk for each vowel

The task sounds like one question, but each character has to be compared with ten different letters. There are five vowels, and each has a small and a capital form. Miss one of the ten, and the count is wrong.

The simplest way is to look for one letter at a time. Walk the whole string and count every `a`. Walk it again for `e`, and carry on until all ten letters have had their turn.

The picture below runs this on the first example, `s = "Alice"`. The grid has a row for each character and a column for each vowel letter. Watch the columns: most walks read the whole string and find nothing.

<figure data-figure="column-by-column"></figure>

The total is right, because a character can equal only one of the ten letters. It is never counted twice.

The cost is ten walks of `n` characters. Ten is fixed, however long the string is, so this is O(n) time. It keeps only the count, so it is O(1) space. At 100,000 characters that is a million comparisons, which is quick. But it reads the same text ten times, and it needs the whole string at hand to start over.

## Scan each character

Turn the question round. Instead of asking where each vowel is, ask each character whether it is a vowel. That answer depends on nothing else in the string, so one look at each character is enough.

Keep the ten letters in a short string, `vowels`. For each character, check whether it is in there, and if so add one to the count.

The picture below fills the same grid, but now each step settles a whole row. Once a row is settled, we never read that character again.

<figure data-figure="row-by-row"></figure>

### Why the count is right

Every character is asked about exactly once, and it adds one or nothing. So a repeated vowel counts each time, as it should: `"Mississippi"` gives 4.

The letters in `vowels` decide everything. The usual slip is to list only the five small ones. The picture below runs that version on the same string.

<figure data-figure="small-letters-only"></figure>

To a computer, `A` and `a` are two different characters. So the capital in `"Alice"` is missed, and on `"AEIOU"` that version returns 0 when the answer is 5.

### Cost

Checking one character takes at most ten comparisons, so the whole scan is O(n) time. That is the same growth as ten walks. What we gain is a single read of the string, and a check that can stop as soon as a letter matches.

Only the count and the ten letters are kept, so it is O(1) space.
