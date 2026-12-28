## Take from the word with the larger rest

At every step there are only two choices: the front letter of `word1` or the front letter of `word2`. When those letters differ, the choice is easy. The hard part is what to do when they are the same.

We could try both choices at every step and keep the largest result. Two words of 3 and 5 letters already give 56 orders. The number of orders grows so fast that two words of 3,000 letters are out of reach. We need to know the right choice without trying both.

### When the front letters differ

Take the bigger one. An earlier letter counts for more than everything after it. A smaller letter here can't be made up for later.

### When they tie

The letter itself is no help, since both words offer the same one. It is tempting to take it from `word1` and move on. The picture below does that on `aca` and `acbab`. Watch the third letter.

<figure data-figure="front-only"></figure>

The tie was not harmless. Each word hides different letters behind the same front. The picture below takes that first `a` both ways.

<figure data-figure="either-way"></figure>

So a tie is settled by reading on, to the first place where the two words differ. The word with the bigger letter there should go first, because its bigger letter then comes out sooner.

That is exactly how two strings are compared. What is left of a word is called a suffix, and the whole rule is one comparison: take the front letter of the larger suffix. Making the best choice now and never going back is called a greedy algorithm.

The picture below runs it on the same words. Watch the purple column: it decides each step.

<figure data-figure="walk"></figure>

At step 6, `word1` has only `a` left and `word2` has `ab`. No letters differ, but `word1` runs out first. The longer one is larger, so `word2` gives its `a` and its `b` comes next. String comparison follows this rule already.

### Why it's correct

Differing fronts are settled above. For a tie, take any merge that starts with the word whose rest is smaller. Swap the words' roles in it: wherever it took from one word, take from the other.

While both words are still in their matching part, the swapped merge has the same letters. If the two words get level there, both merges can finish the same way. If they never do, the first merge reaches the difference in the smaller word. At that place the swapped merge has the larger word's bigger letter. So starting with the larger word is never worse.

When the two rests are equal, either word will do.

The near-miss is to read only one letter past the tie, and to take from `word1` if that letter matches too. On `abcd` and `abce`, the first three letters all match. That version takes the first `a` from `word1` and gets `abcdabce`, but the answer is `abceabcd`.

### Cost

Let `n` be the total number of letters. Each step takes one letter, so there are at most `n` steps. A step copies and compares what is left, up to `n` letters. That is O(n²) time in the worst case, when the words are long runs of the same letter. With 3,000 letters in each word that is about nine million quick letter comparisons.

The copies and the result use O(n) space.
