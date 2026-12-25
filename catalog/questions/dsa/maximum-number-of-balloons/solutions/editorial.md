## Cut one word at a time

The letters are mixed up, and some letters of the word are needed twice. So looking for the word inside the text won't work. We have to share out single letters.

Start the way you would with scissors:

1. Look for a `b` in the pile of letters and take it out. Then an `a`, then an `l`, and so on through `balloon`.
2. If the whole word is spelled, count one copy and start again with the letters left.
3. If a letter is missing, stop. The copies made so far are the answer.

The picture below runs this on the fourth example, `lobnlabol`. Watch the second copy: its `b` is there, but no `a` is left.

<figure data-figure="cut"></figure>

It is correct, because every copy uses exactly the same letters. It doesn't matter which `l` a copy takes, so there is no better way to share them. Once one letter is missing, no other copy can be made.

The searching is the slow part. Each of the 7 letters may look along the whole pile, and we do this again for every copy. For `n` letters and `k` copies, plus the last attempt that fails, that is O((k + 1) × n) time. The pile is a copy of the text, so it takes O(n) space.

## Count letters, then take the limit

One `l` is as good as another. So we never need to know where a letter is, only how many there are.

First, read the text once and keep a count for each letter. The picture below does this on the same text.

<figure data-figure="tally"></figure>

Now take one letter of the word at a time. If a copy needs one `b` and the text has two, then `b` is enough for two copies. If a copy needs two `l`, divide the count by two and round down.

Every copy needs all five letters, so the letter that runs out first decides. The answer is the smallest of the five results. Any other letter in the text gets a count too, but nothing asks for it.

Watch `l` in the next picture. It has the biggest count, 3, and it is still enough for only one copy.

<figure data-figure="limits"></figure>

This is a frequency count: how many there are of each kind of item. The Python and JavaScript code keep it in a hash map, from letter to count. The other two use a list of 26 numbers.

### Why it is correct

No answer can be higher than the smallest result, because that letter would run out. And that many copies can always be made, because every letter has enough for them. So the smallest result is exactly the answer.

A letter that never appears has a count of 0. It allows no copies, so the answer is 0.

### The trap: what one copy needs

Two shortcuts go wrong on very short texts.

- **Treating every letter as needed once.** On `balon` every count is 1, so this says 1. The word needs two `l` and two `o`, and the answer is 0.
- **Halving every count.** On `balloon` this halves the single `b` to 0. But `b`, `a` and `n` are needed only once, and the answer is 1.

### Cost

The text is read once, with constant work for each letter. The five divisions take the same time for any text. That is O(n) time. There are only 26 letters, so there are at most 26 counts, and the extra space is O(1).
