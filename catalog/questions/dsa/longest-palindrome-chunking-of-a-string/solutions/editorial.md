## Try every match at the ends

The first piece must equal the last. Often several lengths make that true, and it isn't clear which one leads to the most pieces.

So try them all. For each length up to half the text, compare that many letters at the two ends. If they are equal, cut both off. The middle is the same question on a shorter text, so a recursive call solves it. Add two for the pieces just cut.

Two cases need no match. A text can always stay whole, which makes one piece. An empty middle makes none.

The picture below runs this on `ababxabab`. Each line down is one way to cut, named by the piece taken from each end. Watch for the text that appears twice.

<figure data-figure="every-cut"></figure>

Nothing is missed, because every allowed first piece is tried. But the same middle is solved again each time a different cut reaches it.

In a text of one repeated letter, every length matches. The number of calls then doubles with every two letters added. That is O(2^(n/2)) time. The calls that are still open each hold their own text, so the space is O(n²).

## Shortest matching ends first

We can stop choosing. Cutting at the shortest match never gives fewer pieces than cutting at a longer one.

Look at `ababxabab` again. The ends match at `ab`, and also at `abab`. The picture below marks the long piece first, then the short one inside it.

<figure data-figure="longer-match"></figure>

The long piece begins with `ab` and ends with `ab`. So each `abab` can be cut into `ab`, `ab`, and the list still reads the same from both ends. Three pieces become five.

So take the first match, cut it, and start again on the middle. Always taking the best-looking choice now and never going back is called a greedy approach. In the picture below, watch the lengths grow until the ends are equal, then start again at one.

<figure data-figure="shortest-first"></figure>

### Why it is always safe

Call the shortest match S and any longer match L.

- **L begins and ends with S.** The text starts with L and with S, so L starts with S. The text ends with both too, so L ends with S.
- **The two copies of S inside L don't overlap.** If they did, the shared letters would both begin and end S. Those letters would be a shorter match, and S is already the shortest.

So every L can be cut into S, whatever lies between, and S. Do that to both copies of L. The list still reads the same both ways, and it has more pieces. Leaving the text whole is worse too: one piece, when a match gives at least two.

### Where it goes wrong

Taking the longest match first looks just as natural. On `ababxabab` it stops at 3 pieces, and the answer is 5. On `aaaaaa` it returns 2, and the answer is 6.

The end of the loop needs care too. If letters are left and no length matches, they are one more piece. If nothing is left, as in `aabbaa`, add nothing.

### Cost

Each failed comparison makes the length one letter longer, and each cut removes that length from both ends. So there are at most about `n` comparisons. Each looks at up to `n/2` letters from each end, so the time is O(n²). The pieces being compared are copied out, which takes O(n) space.
