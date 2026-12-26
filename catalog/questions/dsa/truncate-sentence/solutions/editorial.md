## Stop where the k-th word ends

Code gets the sentence as one string of characters. Nothing in it says where the `k`-th word ends, so we have to find that place.

The first idea is to split the sentence at its spaces, take the first `k` words and join them with spaces again. This is correct and short to write. But it copies every word into a list, even when `k` is 1. Then it puts back the same spaces it took out.

The answer is already there, at the front of the sentence. We only need to know where to stop.

The picture below puts each word of the first example on its own row, with the space after it. Watch how the numbers match.

<figure data-figure="space-ends-word"></figure>

Each space ends one word, so the `k`-th space comes right after the `k`-th word. Walk from the left and add one to `count` at each space. When `count` reaches `k`, return everything before that space.

The picture below runs this with `k = 2`. Watch `count`: it changes only at a space.

<figure data-figure="walk"></figure>

### When there is no k-th space

The last word has no space after it. So when `k` is the number of words, the walk reaches the end and `count` is still one below `k`. The picture below shows this on `"Alpha Beta"` with `k = 2`.

<figure data-figure="whole"></figure>

Every word is kept, so the code returns `s` as it is. A sentence of one word takes the same path. It needs no rule of its own.

### Why it is correct

Words are separated by exactly one space, and no space stands at either end. So after `count` spaces, exactly `count` words have ended. At the `k`-th space, the text before it holds the first `k` words and the single spaces between them. That is the answer, character for character.

### Two ways to get it wrong

**Stopping one space early.** It is tempting to stop at space `k - 1`, because `k` words have `k - 1` spaces between them. But that space comes before the `k`-th word. The picture below shows the word it loses.

<figure data-figure="early"></figure>

With `k = 1` it goes wrong the other way. The code compares `count` with 0 only after adding one, so it never stops. On `"Alpha Beta Gamma"` this version returns the whole sentence, not `"Alpha"`.

**Cutting after the walk has ended.** The last character read is a letter of the answer. Returning everything before position `i` there drops that letter: `"Alpha Beta"` becomes `"Alpha Bet"`. When the walk ends, return all of `s`.

### Cost

For a sentence of `n` characters, the walk reads each one at most once and stops at the `k`-th space. Copying the answer also takes at most `n` steps. So the time is O(n).

The returned string can be as long as the sentence, so the space is O(n). Besides it, the code stores only a position and a count.

Splitting has the same O(n) time and space. What the walk saves is the list of words, and reading what comes after the `k`-th word.
