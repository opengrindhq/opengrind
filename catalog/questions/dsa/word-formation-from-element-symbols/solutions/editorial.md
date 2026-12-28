## Try every symbol at the front

Often more than one symbol fits at the same place, and each choice changes what is left.

The tempting idea is to take the longest symbol that fits, then move on. With the symbols `A`, `AB` and `BC`, that takes `AB` from `ABC` and strands the `C`. But `A` then `BC` works. We must count every way, so we try every symbol that fits.

After the first piece, what is left is the same question on fewer letters. So `count_from(start)` counts the ways to build the letters from `start` to the end. It tries each symbol that fits at the front, and adds the counts for what is left after each one. When nothing is left, a way is finished, and that counts as 1.

The picture below runs it on the second example, `NONe`. Watch the two orange boxes: both ask about the same letters.

<figure data-figure="calls"></figure>

The count is right, because every symbol that fits is tried in every call. But nothing is kept, so the same letters are worked out again and again. Each gap between two letters is either a cut or not, so there are at most 2^(n-1) ways to cut a word of `n` letters, and the search walks every one that uses only symbols. That is at most O(2^n) time, and O(n) space for the calls waiting on each other.

## Count splits for each prefix

The number of ways to build the same letters never changes, so work it out once. This is easier from the other end, by looking at the last piece.

A prefix is the first few letters of the word. The picture below takes the last piece off each way to build `NONe`, then does the same to the prefix `NO`.

<figure data-figure="last-piece"></figure>

Take the last piece off a way, and a way to build a shorter prefix is left. So the count for a prefix is a sum. For each symbol that ends it, add the count of the prefix before that symbol.

Keep these counts in a row of boxes, `ways`, where `ways[k]` is for the first `k` letters. `ways[0]` is 1: there is one way to build nothing. For each `end`, try each last piece `word[start:end]`, up to `longest` letters, the length of the longest symbol. If the piece is a symbol, add `ways[start]` to `ways[end]`. The symbols sit in a set, so each check is quick.

Step through the picture below. Watch the arrows: each one adds an earlier box to the purple one. A crossed-out piece adds nothing.

<figure data-figure="boxes"></figure>

Building each answer from smaller answers already worked out is called dynamic programming.

### Why it's correct

When the loop reaches `end`, every box before it is final. Every way to build this prefix has exactly one last piece, and the loop tries each length a symbol can have. So no way is missed, and none is counted twice. If a prefix can't be built, its box holds 0, so a symbol after it adds nothing.

Two slips break this. If `ways[0]` is left at 0, every box stays 0, and `CON` gives 0 when the answer is 1. If the loop stops at the first symbol that fits, `NONe` gives 1 when the answer is 2.

The counts grow fast: 5,000 letters `A` with `A` and `AA` give a number of about a thousand digits. So take the remainder after every addition. It doesn't change the final remainder, and the numbers stay small.

### Cost

Each of the `n` boxes tries at most `L` last pieces, where `L` is the length of the longest symbol. That is O(n * L) time, since a piece is at most three letters and checking it takes constant time. The boxes take O(n) space.
