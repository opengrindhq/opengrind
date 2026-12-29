## Spend pairs on the shortest words first

Swaps can put any letter in any word. So there are far too many ways to arrange the letters, and trying them all is hopeless.

### What a palindrome costs

Look at the boxes, not at the letters in them. A palindrome's first letter must match its last, the second must match the one before the last, and so on inward. Each of those matches uses up one pair of equal letters. The picture below marks them on example 4.

<figure data-figure="costs"></figure>

So a word of length `L` needs `L // 2` pairs, which is half the length, rounded down. The letters it holds now make no difference.

### What we have to spend

The other half is how many pairs exist. A letter with `count` copies makes `count // 2` pairs, wherever those copies sit now. Add these up over all the words together. Watch the pool grow in the picture below.

<figure data-figure="pool"></figure>

The four words need 6 pairs and the pool holds 4. So which words do we give up?

One sure way is to try every group of words and keep the largest group the pool can pay for. But `n` words make 2ⁿ groups. With 1000 words that never finishes.

### Buy the cheapest first

Every palindrome adds one to the answer, whatever its length. A short word never costs more than a long one. So sort the lengths and pay for the words from shortest to longest, until one costs more than the pool has left.

The picture below runs this. Watch what the longest word asks for at the end.

<figure data-figure="spend"></figure>

Paying for `planet` would take 3 pairs and add one palindrome. The same 3 pairs pay for both `meal` and `tea`, which adds two.

### Why it's correct

Compare groups of the same size. The three shortest words need no more pairs than any other three, and the four shortest no more than any other four. Here the four shortest don't fit, so no group of four does. Taking the cheapest choice each time and never undoing it is called a **greedy** algorithm.

We also have to be sure the letters can really be placed. Put the paid pairs in first. There are exactly as many letters as boxes, so the letters that remain fill the middles and the words we gave up.

<figure data-figure="placed"></figure>

### The traps

- **Taking the words as listed.** With `words = ["ab", "c"]` there are no pairs. The word `ab` can't be paid for, and stopping there returns 0. But `c` is free, so the answer is 1.
- **Charging for the middle letter.** Rounding half the length up makes a one-letter word cost a pair. On `["a", "b", "c", "d"]` that returns 0, and the answer is 4.
- **Counting pairs inside each word.** In example 2, the two `z`s sit in different words, and they still make a pair. Without it the count is 3, and the answer is 4.

### Cost

Let `S` be the total number of letters and `n` the number of words. Counting reads every letter once, and sorting the lengths takes O(n log n). The time is O(S + n log n). The list of lengths takes O(n) space, and the counts hold at most 26 letters.
