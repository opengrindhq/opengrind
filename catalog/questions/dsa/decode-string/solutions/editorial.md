## Replace the innermost groups until none are left

A group `k[text]` is easy to write out when its text is only letters. But the text may hold another group, and then we don't know yet what to copy.

So start with the groups that hold only letters. `2[c]` becomes `cc`. Once those are written out, the groups around them hold only letters too. Go over the string again, and repeat until no bracket is left.

The picture below runs this on the second example, `3[ab2[c]]`. Each pass removes one level of brackets.

<figure data-figure="innermost-first"></figure>

It is correct, because a group is copied only when its text is complete.

Let `d` be the depth of the nesting, `n` the length of the input and `m` the length of the decoded text. Each of the `d` passes reads and rebuilds the whole string, which is never longer than `n + m`. That is O(d × (n + m)) time and O(n + m) space.

The slow part is reading the same letters again on every pass. We would like to read each character once.

## Read left to right with a stack of saved states

Read `x2[ab]y`, the fourth example, from the left. At the `[`, we have the text `x` and the count 2. We can't use the 2 yet, because we haven't seen what to copy. We only know that at the `]`.

So let the outside wait. Keep the text being built and the count being read, and handle four kinds of character:

- **A digit** extends the count: `count × 10 + digit`.
- **A letter** goes at the end of the text.
- **A `[`** saves the text and the count, then starts both fresh for the group.
- **A `]`** takes back the saved pair. The new text is the saved text, then the group's text repeated.

The picture below runs this. Watch the `x`: it waits while the group is read, then comes back in front of the copies.

<figure data-figure="one-group"></figure>

### Groups inside groups

Several groups can be open at once, and each has its own saved pair. A `]` always closes the group that opened last. So the pair saved last is needed first. A stack gives exactly that: you add and take only at the top.

The picture below runs the second example, `3[ab2[c]]`. At the first `]`, the pair on top belongs to the inner group.

<figure data-figure="nested"></figure>

### Why it is correct

The current text is always the decoded text of the innermost open group, as far as we have read. A letter keeps that true.

A `]` keeps it true as well. The group's text is complete, so its copies are exactly what belongs after the saved text. When the string ends, no group is open, and the text is the whole answer.

### Two slips

**Reading a count as one digit.** The picture below runs that mistake on the third example, `10[a]`. The 0 replaces the 1, so the `a` is written 0 times instead of 10.

<figure data-figure="one-digit"></figure>

**Saving only the count at a `[`.** On `a2[bc]d` the `a` is lost, and the result is `bcbcd`. The answer is `abcbcd`.

### Cost

Each character is read once. The rest of the work is copying text at the brackets. A text is never longer than the answer, so one bracket copies at most `m` letters. With `g` groups, that is O(n + g × m) time.

The input has at most 30 characters, so `g` is tiny, and the length of the answer decides the time.

The texts on the stack are separate parts of the answer, so together they hold at most `m` letters. With one pair for each open group, the space is O(n + m).
