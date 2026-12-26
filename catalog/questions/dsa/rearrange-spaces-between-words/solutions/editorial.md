## Count, share out, join

Every gap must have the same number of spaces, but the text doesn't say what that number is.

One way is to try sizes. Write the line with 1 space in every gap, then with 2, then with 3. Stop when the line would need more spaces than the text has, and keep the last size that fitted. Take 100 characters that are two one-letter words and 98 spaces. That is 98 lines, about 5,000 characters written, to return a line of 100. It is still instant at this limit, but almost all of the writing is thrown away.

We can know the size before writing anything. A gap is the place between two neighbouring words, so `w` words make `w - 1` gaps. Divide the number of spaces by the number of gaps. The whole part of the result is the size of every gap. The remainder is the number of leftover spaces, which go at the end.

The picture below runs this on `"ab cd  e  f"`, which has 5 spaces and 4 words. Watch the grid at the step where the spaces are handed out. The second turn has too few spaces to reach every gap.

<figure data-figure="share-out"></figure>

### Why the gaps can't be wider

After the division, the leftover spaces are always fewer than the gaps. Making every gap one wider takes one space for each gap, so there are never enough. Making only some gaps wider would leave them unequal. So this size is the largest one allowed.

The place of each space in the text never matters. Spaces at the start or end of the text are counted like any others.

### Where the leftover spaces go

It is easy to get the size right and then lose the leftover spaces, or write them in front. The picture below shows both mistakes on the second example, beside the right line. The test `uneven-split` catches both: for `"a  b c"` the answer is `"a b c "`, with one space at the end.

<figure data-figure="where-leftover"></figure>

A quick check is the length. The new line must be exactly as long as the text. That finds dropped spaces, but not spaces in front.

### One word

One word makes 0 gaps, and nothing can be divided by 0. The test `lone-word-padded` stops code that forgets this. The picture below shows it on `"   solo  "`.

<figure data-figure="one-word"></figure>

So handle one word before the division: write the word, then every space.

### Cost

Splitting the text and counting its spaces read each character a fixed number of times. The loop writes each character of the new line once. With n characters in the text, that is O(n) time. The words and the new line take O(n) space.
