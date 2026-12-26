## Reduce each pair as it closes

An operator can sit between two brackets and still not belong to them. In `((x*y))`, the `*` is inside both pairs, but directly inside only the inner one. So for each pair, we must know which operators are its own.

The direct way checks one pair at a time. From each `(`, walk right to its `)`, skip everything in deeper pairs, and look for an operator. This is correct, but an outer pair walks over all the pairs inside it.

Take `(((a+b)+c)+d)`, grown to 2,499 pairs, close to the longest string allowed. Each pair reads past everything deeper before it meets its own operator. That is over 12 million characters read, for a string of 9,997. The time is O(n²).

### Finish the inner pairs first

An inner pair always closes before the pair around it. So once a pair is checked, we can put one letter in its place. The pair around it then sees only what is directly inside it.

To do this in one read, keep the unfinished characters in a pile, newest on top:

- Anything except a `)` goes on the pile.
- A `)` closes the newest open pair. Take characters off down to its `(`, and note whether an operator came off. Take the `(` off too.
- If no operator came off, the pair is redundant, so return true. Otherwise put one `x` on the pile as a stand-in for the pair.

A pile where you add and remove only at the top is called a stack.

The picture below runs this on the second example. Watch the first `)`: the inner pair comes off with its `*`, and only a stand-in is left of the inner pair for the outer pair to see.

<figure data-figure="one-pass"></figure>

Now the first example. The picture shows only the two closing brackets. The outer pair finds a stand-in above its `(`, and nothing else.

<figure data-figure="doubled-pair"></figure>

### Why it is correct

When a `)` arrives, every deeper pair has closed and is one stand-in. So what lies above the matching `(` is exactly what is directly inside this pair. If an operator is there, the pair is needed. If not, it is redundant. Every pair has a `)`, so none is missed.

### Slips to avoid

**One note for the whole string.** It is tempting to remember only whether an operator has been read so far. On `(a+b)+(c)`, the first `+` makes that note true, and it hides the redundant pair at the end.

<figure data-figure="one-note"></figure>

**Calling every `))` redundant.** The second example, `(a+(b*c))`, ends in `))`, and both of its pairs are needed.

**Leaving the `(` on the pile.** On the same example, the outer `)` then stops at the inner pair's old `(`. It never reaches the `+`, and wrongly returns true.

### Cost

Each character goes on the pile once at most, and each `)` adds one stand-in. Everything on the pile comes off once at most. So the time is O(n).

The pile can hold nearly the whole string, for example when there are no brackets at all. So the space is O(n).
