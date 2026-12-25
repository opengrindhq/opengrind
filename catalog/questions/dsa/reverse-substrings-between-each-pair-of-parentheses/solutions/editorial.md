## Reverse each pair as it closes

A pair can hold other pairs, and each one turns its letters around. So we can't reverse a pair until everything inside it is settled.

Read the string from the left. The first `)` you meet closes a pair with no brackets left inside it, so that pair is ready. The same is true of every `)` after it: any pair inside has already closed.

So keep a list of letters for each open pair, and one more for the letters outside every pair:

- **A `(`** starts a new, empty list on top.
- **A letter** goes at the end of the top list.
- **A `)`** takes the top list off, reverses it, and adds it to the list below.

The pair that opened last closes first, so the lists form a stack: you add and take only at the top.

The picture below runs this on `(ab(cd)ef)`. Watch `cd`. It becomes `dc` when its own pair closes, and turns back when the outer pair closes.

<figure data-figure="close-and-turn"></figure>

### Why it is correct

When a pair closes, its list holds the settled text of everything inside it. Reversing that list is exactly what the pair asks for. The result then counts as plain letters of the pair around it.

A tempting shortcut is to reverse only the outermost pairs. On `(ab(cd)ef)` that gives `fedcba`. The answer is `fecdba`, because `cd` must be turned twice.

### Cost

A letter is moved once for every pair around it. With `n` characters, there can be about `n / 2` pairs, one inside another. That makes O(n²) time in the worst case. Each letter is in one list at a time, so the space is O(n).

With at most 2,000 characters this is fast. But we move the same letters again and again, only to turn them back.

## Jump to the partner and turn around

Reading a stretch from right to left gives its letters reversed. So we don't have to move any letters. We only have to walk through each pair in the right direction.

For that, each bracket must know its partner. One pass finds them all. Keep the positions of the open brackets on a stack. A `)` belongs to the bracket on top, the last one still open. The picture below matches the brackets of the same string.

<figure data-figure="find-partners"></figure>

Now walk from the left end and copy each letter you pass. At a bracket, jump to its partner and turn around. You enter the pair at its far end and walk it backwards.

The picture below runs the walk. Watch the direction: it is left inside the outer pair, and right again inside the inner one.

<figure data-figure="walk"></figure>

### Why it is correct

The direction depends on how many pairs are around you. Inside one pair, you walk against the outside direction. Inside two pairs, you have turned twice, so you walk the original way. That matches the letters: reversed twice, they are back in order.

The walk leaves a pair by its other end. When you have crossed the whole inside, you stand on the bracket where you jumped in. Its partner is at the far side, so you jump over the finished pair, turn back, and go on as before.

Both halves of the move matter. If you jump but don't turn, you leave the pair at once and skip its letters. On `(ab)` that copies nothing, and the answer should be `ba`.

### Cost

Matching the brackets reads each character once. The walk copies each letter once, and jumps twice for each pair: once to go in and once to leave. So the time is O(n), however deep the pairs are. The partners, the stack and the copied letters take O(n) space.
