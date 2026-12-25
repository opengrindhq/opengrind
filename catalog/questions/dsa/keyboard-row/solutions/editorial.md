## Give each letter a row number

A word doesn't say which row it belongs to. We have to find the row of each letter, then compare.

The direct way is to search the rows. For each letter, look through `qwertyuiop`, then `asdfghjkl`, then `zxcvbnm`, until it turns up. This is correct, and quick enough for 20 words. But it searches up to 26 keys for one letter, and searches again each time that letter comes back.

A letter's row never changes, so work it out once. Give the rows the numbers 0, 1 and 2, and store the number for every letter. The picture below fills in the numbers, one row at a time.

<figure data-figure="number-keys"></figure>

This is a lookup table: give it a letter and it gives back the row number, with no search.

Now a word can be read as numbers. **It stays on one row exactly when all its row numbers are equal.** The picture below reads four words this way. Watch the colours: a word in one colour is kept, and a word in two is dropped.

<figure data-figure="one-number"></figure>

The code can check this in two ways. Python and JavaScript collect the numbers in a set, which holds each different number once, and keep the word if the set has one number in it. C++ and Java compare every number with the first letter's and stop at the first difference. Both give the same answer.

### Capitals

The table holds small letters only, so look letters up in a lower-case copy of the word. Add the original word to the result, not the copy. `BMX` must come back as `BMX`.

Code that skips this step finds no row for a capital letter. So it can drop a good word, keep it only by accident, or crash. The test `top-row-words` catches it, on `Quiet`.

### Why every letter counts

It is tempting to compare only the first and last letters. The picture below tries that on the same words.

<figure data-figure="only-the-ends"></figure>

A word is ruled out by a single letter on another row, and that letter can be anywhere. In the test `first-last-trap`, it is the `a` in the middle of `pap`. So a word can be kept only after every letter has been read.

### Cost

Each letter is looked up once, in constant time. That is O(n) time, where n is the number of letters in all the words together. The table always has 26 letters, so its size is constant. The lower-case copy takes O(L) space, where L is the length of the longest word. The result list is extra, as it is the answer.
