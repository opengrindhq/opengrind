## Try every collection of words

Words compete for letters. Writing one word can use up a letter that a better pair needed, so you can't judge a word alone.

The simplest way is to judge whole collections. Each word is written or left out, so n words make 2^n collections. For each one, count the letters it needs. If no count is above the supply, the collection fits, and its score can be the best.

The picture below counts all eight collections of the first example. Compare each row with the top one.

<figure data-figure="every-collection"></figure>

It is correct, because no collection is skipped. With at most 14 words there are at most 16,384 of them.

### Cost

Counting one collection reads up to n words of up to L letters each. That is O(2^n · n · L) time. The counts always have 26 entries, so the extra space is O(1).

The last row of the picture shows the waste. `add` and `cab` together already needed two `a`s. Adding `dee` could not fix that, yet we counted all three words from the start.

## Walk the words with the letters counted

### Why not take the best word first?

It is tempting to skip the collections and write the highest-scoring word that fits, again and again. The picture below runs that on the test `greedy-trap`.

<figure data-figure="best-word-first"></figure>

It returns 7, but the answer is 10. The best word used a letter from each of the other two. So we still have to consider every collection, only with less work.

### Drop what can't fit

A larger collection needs every letter the smaller one needed, and more. So once a collection runs out of a letter, every larger collection built on it runs out too.

That suggests building collections one word at a time, with a count of each letter still free:

1. Take a word's letters, lowering each count by one. If a count falls below zero, the word doesn't fit.
2. If it fits, add its score and try each word after it in the same way.
3. Give the letters back, whether the word fitted or not. Then move on to the next word.

Taking a choice, exploring what follows and then undoing it is called backtracking.

In the picture below, watch the count of `a` when `cab` is tried after `add`. One failed try crosses out two boxes.

<figure data-figure="take-or-skip"></figure>

### Why nothing is missed

Words are only added in list order, so each collection has exactly one box. A box is either scored, or crossed out because it holds words that already ran out of a letter. No collection that fits is ever crossed out.

Two slips break this:

- **Stopping at a word that doesn't fit.** A later word may still fit. On `partial-letters` the first word can't be written, so stopping there returns 0 instead of 11.
- **Giving letters back only when the word fitted.** In the first example, `cab` takes the `c` before it finds no `a`. If those letters aren't returned, `cab` can't be written later, and the result is 8 instead of 11.

### Cost

Each try is a different collection, so there are fewer than 2^n tries. A try takes and returns at most L letters. That is O(2^n · L) time, and cut boxes make it less. The walk goes at most n words deep and remembers the letters each one took, so it needs O(n · L) space.
