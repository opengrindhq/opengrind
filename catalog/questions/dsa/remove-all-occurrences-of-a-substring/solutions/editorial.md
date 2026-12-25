## Find the leftmost copy and cut, until none are left

Some copies of `part` are not in `s` at the start. In `aabcbc` with `part = "abc"`, there is only one copy. Cutting it brings an `a` and a `bc` together, and they make a second one.

The direct way is to do what the question says. Find the leftmost copy, cut it out, and join the two sides. Then search the shorter text from its first letter again. Stop when a search finds nothing.

The picture below runs this on `aabcbc`. Watch the two tinted letters: they were apart until the cut.

<figure data-figure="cut-by-cut"></figure>

It is correct, because every cut follows the rule exactly.

### Cost

Let `n` be the length of `s` and `m` the length of `part`. There are at most `n / m` cuts. Before each one, a plain search may compare up to `m` letters at each of `n` positions. That multiplies to O(n²) time, with O(n) space for the shorter copy.

Most of that work is repeated. After a cut, the letters before it are read again, though they held no copy a moment ago.

## Build the text on a stack and pop each finished copy

Read `s` once, one letter at a time, and keep the text that is left so far. A copy is complete only when its last letter lands. So after each letter, only the end of the kept text can hold a new copy:

1. Add the letter to the end.
2. If the last `m` letters spell `part`, remove them.

We add and remove letters only at one end, so the kept text is a stack. Its top is the newest letter.

The picture below reads the same `aabcbc`. Watch the first `a`. It waits at the bottom while a copy is cut above it, and then the last `bc` lands beside it.

<figure data-figure="check-the-top"></figure>

### Why it finds every copy

After each step, the stack holds no copy of `part`. A new letter can complete one copy at most, the one that ends with it. The check sees that copy at once.

After a cut, there is nothing to check again. The stack is back to a text it held before, and that text had no copy in it.

A copy made by a join is no special case. The next letter of `s` lands beside whatever the cut left on top. That is exactly how the two sides join.

### Why it cuts the leftmost copy

All copies have the same length. So the copy that ends first also starts first, and that is the leftmost one. This matters when copies share a letter. In `cdcdc` with `part = "cdc"`, cutting the first copy leaves `dc`. Cutting the second would leave `cd`.

<figure data-figure="shared-letter"></figure>

### The trap: searching on from the cut

It is tempting to speed up the first approach by searching on from where the copy was. But a join can make a copy that starts before that position. On `aabcbc`, this version returns `abc`, and the answer is empty.

<figure data-figure="never-looks-back"></figure>

A single call that replaces every copy fails on the same string. It removes only the copies that were there at the start.

### Cost

Each of the `n` letters is added once, and each check compares at most `m` letters. So this is O(n · m) time. The stack can hold every letter: O(n) space.

When `part` is short, that is close to one plain pass over `s`. When `part` is about half as long as `s`, `n · m` is no better than the first approach's bound. The gain is that no finished text is searched again.
