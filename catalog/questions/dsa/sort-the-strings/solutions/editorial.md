## Keep or reverse, one word at a time

The hard part is that a word can fit perfectly and still block the words after it.

The picture below shows a tempting rule going wrong on the last example. It keeps a word whenever it fits, and reverses it only when it doesn't. Watch the first word, `tab`, which nothing seems wrong with.

<figure data-figure="keep-if-it-fits"></figure>

So we can't settle a word by looking only at the words before it. The simple fix is to try everything: keep or reverse each word, and check the order. That is correct, but `n` words have 2ⁿ combinations. It is far too slow for 100,000 words.

### What the next word needs to know

Order is checked between neighbours only. Whether `rug` fits depends on the word just before it, and on nothing earlier.

That neighbour has only two versions, kept and reversed. So everything before it shrinks to two totals:

- the cheapest cost so far, if this word is kept;
- the cheapest cost so far, if this word is reversed.

The first word starts them at 0 and `costs[0]`. After that, take each version of the next word in turn:

1. Compare it with both versions of the word before. Each one that comes no later in the alphabet may stand in front.
2. Build on the cheaper total among those.
3. Add `costs[i]` if this version is the reversed one.

If neither version can stand in front, this version is out of reach, and its total is infinity.

Step through the picture on the same example. On top, blue versions may come before the purple one, and crossed-out ones may not. Below, the blue box is the total it builds on. Watch what happens to the 2 under `tac`.

<figure data-figure="two-totals"></figure>

At the end, the smaller of the last two totals is the answer. If both are infinity, no choice works, so return -1. That happens on `words = ["b", "a"]`, where neither version of `a` can follow `b`.

### Why nothing is missed

Take the cheapest valid choice in which this word is, say, reversed. The word before it was either kept or reversed, and we compared with both. The part before must also be the cheapest for that version. If a cheaper one existed, we could swap it in, and this word would still fit.

Building each answer from smaller, final answers like this is called dynamic programming.

Two mistakes break it:

- **Comparing only with the word as written.** The word before may have been reversed, so both of its versions count. On the last example, that mistake returns 11 instead of 16.
- **Demanding a strict rise.** Equal neighbours are in order. With `<` in place of `<=`, `["aa", "aa", "aa"]` gives -1 instead of 0.

### Cost

Say the longest word has `L` letters. Each word is reversed once and takes four comparisons, each at most `L` letters long. So the time is O(n × L).

Only the last two totals are stored. The reversed words take O(n × L) space. Reversing each word only when it is needed would cut that to O(L).
