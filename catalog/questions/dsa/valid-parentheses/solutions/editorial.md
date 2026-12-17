## Keep removing matched pairs

Every closing bracket needs a partner, but the partner may be far to its left, with other brackets in between.

Some pairs are easy to see. In `([]{}))`, the `[` stands right next to its `]`. Nothing sits between them, so the pair is finished. Cut it out, and the rest is balanced exactly when the whole string was.

So read the string and cut every such pair: `()`, `[]` and `{}`. Then read what is left and do it again. Stop when a pass cuts nothing. If the string is empty by then, it was balanced.

The picture below runs this on the fourth example. Watch the round brackets: the first two to pair start far apart and end up as neighbours. The last one never finds a partner.

<figure data-figure="remove-pairs"></figure>

It is correct, but it reads the same brackets again and again. When each pair sits inside the next, as in `([{}])`, a pass may cut only one pair. That makes up to `n / 2` passes over the string, so O(n²) time. The shortened copies take O(n) space.

## One pass with a pile of open brackets

Read the string once, from the left. When a closing bracket arrives, which opening bracket can it close?

Only the newest one still open. Closing an older one would leave the newer one open inside a finished pair, and nothing later could mend that.

So keep the open brackets in a pile, newest on top:

1. An opening bracket goes on top.
2. A closing bracket must find its own kind on top. The two pair, and the top comes off.
3. If the top is another kind, or the pile is empty, the answer is `false`.

The picture below walks the first example, `{[()]}`. Watch the pile after a pair comes off: the bracket under it is on top again. That is what cutting the pair out did, without reading anything twice.

<figure data-figure="pile"></figure>

A pile where you add and take only at the top is called a stack.

### The three ways to fail

**The wrong kind is on top.** Counting each kind would accept the second example, `([)]`, because the counts are equal. The pile also keeps the order.

<figure data-figure="wrong-top"></figure>

**The pile is empty.** In the fourth example, `([]{}))`, the last bracket has nothing to close. Check for an empty pile before you look at its top, or the code may crash here.

<figure data-figure="empty-pile"></figure>

**The pile is not empty at the end.** In the third example, `(((`, no step ever fails. So the last line must return whether the pile is empty, not simply `true`.

<figure data-figure="left-open"></figure>

### Why it is correct

Each closing bracket has one possible partner, and the pile always has it on top. So a pair that comes off is never a guess, and a mismatch is final. If every bracket pairs and the pile ends empty, the string is balanced.

### Cost

Each bracket goes on the pile at most once and comes off at most once, so this is O(n) time. If every bracket opens, the pile holds the whole string: O(n) space.
