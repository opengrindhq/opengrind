## Try every order

Each piece is harmless alone. The trouble is where two pieces meet: `AA` then `AB` makes `AAAB`, and that has three A's in a row.

So ask what may follow each piece:

- After `AA`, only `BB` fits. `AA` or `AB` would add a third A.
- After `BB` or `AB`, the string ends in B. `AA` and `AB` fit, but `BB` would add a third B.

The last piece is all we need to remember. The simplest plan is to add one piece that fits, go on from there, then come back and try the others. The longest string found is the answer.

The picture below does this with one piece of each kind. Watch for the order that gets stuck with an `AB` still unused.

<figure data-figure="every-order"></figure>

No order is skipped, so this is correct. But the string may end in B many times, and each time there can be two pieces to try. That is up to O(2^(x + y + z)) time, far too slow for 50 of each. The calls go as deep as the number of pieces, so the space is O(x + y + z).

## Lay the pieces in turn

Most of those choices don't matter. Look at each kind of piece in turn.

**`AB` is always safe.** It fits after any B and leaves the string ending in B again. So use every `AB` early, before the string can end in `AA`.

**`AA` and `BB` need each other.** Every `AA` except the last needs a `BB` after it. Every `BB` except the first needs an `AA` before it.

So lay all the `AB` pieces, then take turns: `AA`, `BB`, `AA`, and so on. The picture below runs this with 5 `AA`, 2 `BB` and 1 `AB`. Watch the `BB` row: when it is empty, the next `AA` is the last.

<figure data-figure="lay"></figure>

When there are more `BB` than `AA`, one `BB` can go at the very start. It is the only `BB` that needs no `AA` before it. The next picture shows that case.

<figure data-figure="bb-first"></figure>

This is greedy: one rule picks each piece, and we never go back. It takes O(x + y + z) time. Keeping the pieces laid takes O(x + y + z) space too.

## Count the pairs and one extra piece

We only need the length, so we can count the pieces without laying them.

- **Pairs.** `AA` and `BB` take turns, so each pair is one of each. The smaller count is the number of pairs.
- **Extra.** If one kind has more, one more piece of it fits at an end.
- **`AB` pieces.** All of them fit.

Add these up, then double the total, since each piece is 2 letters. The picture below counts the same 5 `AA`, 2 `BB` and 1 `AB`.

<figure data-figure="count"></figure>

### Why no string is longer

With more `AA` than `BB`, every `AA` except the last uses up one `BB`. So we can use at most `y + 1` of them. With more `BB`, every `BB` except the first uses up one `AA`, so at most `x + 1` fit. Our count reaches that limit, and it uses every other piece.

### The trap: equal counts

When `x` equals `y`, the pairs already use every `AA` and every `BB`. There is no extra piece to add. The picture below counts the second example.

<figure data-figure="count-equal"></figure>

Adding one anyway returns 8 for one of each, but the three pieces only have 6 letters.

### Cost

It is a few sums, whatever the counts are: O(1) time and O(1) space.
