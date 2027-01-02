## Count differences at every start

Looking for an exact match, we can drop a start at the first letter that differs. Here one difference is allowed, so we have to read on past it.

The simplest way is to lay the pattern under every start of `s` and compare letter by letter. Forgive the first difference, and give up at the second. The first start that reaches the end is the answer.

The picture below looks for `aaba` in `baaacaab`. Watch the columns: each column is one letter of `s`.

<figure data-figure="every-start"></figure>

This is correct, because every start is checked on its own, from the left. But it reads the same letters of `s` again for each start. With `n` letters in `s` and `m` in the pattern, that is O(n × m) time and O(1) space. Take 100,000 letters `a` and a pattern of 50,000 that ends in `bc`. Each start reads the whole pattern, about 2.5 billion comparisons in all.

## Look up the front, read the rest

At each start, we first read letters that agree. If we knew how many there are, we could jump straight to the first difference.

Join the pattern, a `#` and `s` into one line. For each position, store how many letters from there agree with the front of the line. The front is the pattern, so this is the number we want. The list is called the Z-array, and the method that fills it is the Z-function.

It goes from left to right and keeps the match that reaches furthest right, called the box. The box is a copy of the front. So a position inside it has a twin near the front, whose number is already known.

- **The twin's match ends inside the box.** The same letters are here, so copy the number.
- **It reaches the end of the box or beyond.** Only the letters left in the box are sure. Start with those, then read on.

A position outside the box has no twin, so read from the front.

<figure data-figure="fill"></figure>

Now each start looks up its number, skips the letter that differs, and reads only what follows.

<figure data-figure="skip-front"></figure>

Filling the numbers takes O(n + m) time and space. But the reading after the first difference can still be long. If the first letter differs and the last one does too, each start reads the whole pattern. The worst case is still O(n × m).

## Match lengths from both ends

The letters after the first difference must all agree. We can check that from the other side: how many letters agree, reading from the right?

Say `front` letters agree from the left and `back` from the right. If only one letter differs, both sides stop at that letter, so together they cover all the others. If two or more differ, the sides stop at different letters, and at least two stay uncovered. So a window fits exactly when `front + back >= m - 1`.

We already know how to get the front numbers. For the back numbers, reverse both strings and fill the line again. Reading that line forwards is reading the originals backwards. The code now fills twice, so the fill moves into a helper.

The index needs care. A window's back number belongs to its last letter, at `end`. Reversing `s` moves that letter to `n - 1 - end`, and the pattern and `#` put `m + 1` more places before it. The code calls this position `mirror`.

<figure data-figure="backwards"></figure>

Then each window needs one addition and no reading. Compare the red letters below with the first picture: the same starts fail.

<figure data-figure="both-ends"></figure>

### Why it is right

An exact window has `front = back = m`, so it passes the same test. A version that looks for exactly one difference skips it. On `s = "abcab"`, `pattern = "ab"`, it returns -1 when the answer is 0.

Starts are tried from the left, so the first that fits is the smallest.

### Cost

In each fill, a letter that agrees moves the end of the box right, and a letter that differs ends its position. That is at most two comparisons per position. Two fills and one pass over the starts take O(n + m) time. The reversed strings, the lines and their numbers take O(n + m) space.
