## Compare each word with all the others

A word must pass two tests. Its own length must be even, which you can check on the spot. It must also be as long as any other even word, and that depends on the whole text.

The simplest way is to ask each word directly. Take the words in order and skip the odd ones. For an even word, look through the text for a longer even word. If there is none, this is the answer, because every word before it was ruled out.

The picture below runs this on the second example. In the grid of comparisons, a blue cell is a word that failed to beat the row's word. An orange cell is the one that beat it.

<figure data-figure="compare-all"></figure>

It is correct, but watch the rows for `bb` and `cc`. Both look at the same words and stop at the same `dddd`. Nothing learned for `bb` was kept for `cc`.

With `n` characters there can be about `n / 2` words, and each may look at all the others. That is O(n²) time. The test `short-pairs-then-longer` has 33,332 words of two letters, then `abcd`. Each short word looks all the way to the end, about 1.1 billion looks in total. The list of words takes O(n) space.

## Single pass keeping the best

Any two even words settle one thing between them. The longer one rules out the shorter, and on a tie the earlier one rules out the later. So once you have read a few words, only one of them can still be the answer. Keep that one and forget the rest.

Each new word is compared only with the kept word. It takes the kept word's place when its length is even and strictly longer. Watch the green word in the picture below, and the reason each other word is crossed out.

<figure data-figure="keep-one"></figure>

The five words took one look each. Comparing each with all the others took thirteen on the same text.

### Why it is correct

After each step, the kept word is the first of the longest even words read so far. An odd word changes nothing. A longer even word beats everything before it. A shorter one is beaten, and an equal one came later, so neither can replace it. When the words run out, "read so far" means the whole text.

The comparison must be strict. Writing `>=` lets a later word win a tie: on `ab cd` it returns `cd`, but the answer is `ab`.

The two tests must also be made together. Finding the longest word first, and checking that it is even afterwards, goes wrong on `abcdefg xy`. The longest word has 7 letters, so that code returns `00`. The answer is `xy`.

If no even word turns up, nothing was ever kept, so return `"00"`.

### Cost

Splitting the text and reading the words touches each character a fixed number of times, so this is O(n) time. The list of words takes O(n) space.

You can avoid the list. Walk the characters, and keep where the current word starts. At each space, or at the end of the text, its length is known. Store only the start and length of the kept word. Apart from the returned word, that is O(1) extra space.
