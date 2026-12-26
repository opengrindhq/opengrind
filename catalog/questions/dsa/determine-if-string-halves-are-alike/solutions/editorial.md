## Count vowels in each half

The halves can hold completely different letters and still be alike. So matching them letter by letter gets us nowhere. In `abcdefgh`, the first half has `a` and the second has `e`. Those are different vowels, but one each, so the halves are alike.

What matters is how many vowels each half has. We don't need to remember which ones they were.

So read the string once, from left to right, and keep a count for each half. The position says which half a letter is in. Let `half` be the length divided by 2. Positions below `half` are the first half, and the rest are the second.

A vowel adds one to the count of its half. Any other letter changes nothing. At the end, compare the two counts.

The picture below runs this on `AEioUZ`. Watch the boxes under the string: each vowel adds one, in the colour of its half.

<figure data-figure="count-halves"></figure>

The counts end at 3 and 2, so the answer is false.

### Why it is correct

Each position is either below `half` or not, so every letter belongs to exactly one half. The walk reads each letter once. So each vowel is counted once, on the right side, and the two counts are exactly what the question compares.

### Where it goes wrong

**The middle.** Positions start at 0, so the first half is positions 0 to `half - 1`. It is easy to stop one letter too soon. The picture below makes that mistake on `xbaaxy`, where the letter just before the middle is a vowel.

<figure data-figure="one-early"></figure>

The lost `a` leaves the counts at 0 and 1, so the code returns false. The right counts are 1 and 1, and the answer is true. The test `i < half` puts that letter in the first half, where it belongs.

**Capital letters.** Upper case vowels count too, so the list of vowels needs all ten letters: `aeiouAEIOU`. With only the lower case five, `AIbcEu` gives 0 and 1. The right counts are 2 and 2.

### Cost

Each of the `n` letters is read once. Checking it against ten vowels takes a fixed amount of work, so the time is O(n). We store only the two counts and a few fixed values, so the extra space is O(1).
