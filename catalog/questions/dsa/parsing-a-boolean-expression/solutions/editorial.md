## Evaluate the innermost groups, then repeat

You meet an operator before you know the values it works on. In `|(&(t,f),t)`, the `|` comes first, but one of its values is a whole group that nobody has worked out yet.

Some groups are ready at once. If a group holds only letters, no group sits inside it, so we can work out its value and write that one letter in its place. Then the groups around it may be ready too. Repeat until one letter is left.

The picture below runs this on the fourth example. Blue groups are ready, and green letters are what they became.

<figure data-figure="innermost"></figure>

This is correct, because a group and its value mean the same thing to the group around them. But every pass reads the whole string again, and a pass removes only one level of nesting.

An expression of 20,000 characters can hold 6,666 NOT groups, one inside the other. That takes 6,666 passes, which read about 67 million characters in all. So the time is O(n²), with O(n) space for the string.

## Track open groups on a stack

We read the text again only because a group's operator is far behind us when its `)` arrives. So keep the open groups instead: for each one, its operator and the values it has so far.

A group must close before the group around it can. So the newest open group is always the next to close. A list where you add and remove only at the newest end is a stack, and it keeps the open groups in exactly this order.

Now one pass is enough:

- An operator opens a group. Put it on top of the stack, with no values yet.
- A `t` or `f` is a value of the group on top.
- A `)` closes the group on top. Take it off, combine its values, and give the result to the group below it. If no group is left, the result is the answer.
- A `(` or a `,` changes nothing.

The picture below runs this on the first example. Watch the first `)`: the AND group leaves the stack, and its result becomes a value of the OR group.

<figure data-figure="open-groups"></figure>

To the OR group, a finished group is one more value, the same as a letter. That is why any depth of nesting works with the same few rules.

The next picture goes three groups deep and shows only the closing brackets. It has all three operators.

<figure data-figure="closings"></figure>

### Why it is correct

The top of the stack is always the newest group still open, so each letter and each result lands in the group it stands in. When a `)` arrives, every group inside this one has already closed and handed over its value. So the list of values is complete.

### Three slips

**Splitting at every comma.** On `&(|(f,t),t)`, the first comma belongs to the OR group, not to the AND. Splitting there cuts the OR group in half. The stack avoids this, because a value goes to the group on top.

**Treating AND like OR.** On `&(t,f)`, one true value is not enough for an AND. The answer is false.

**Forgetting the single letter.** On `t`, no group ever opens, so there is no stack to give the value to. The code answers this case first.

### Cost

Each character is read once. Each value is added to one group and combined once, when that group closes. So this is O(n) time.

The stack holds every open group and its values. With deep nesting, or one group with many values, that grows with the string, so it is O(n) space.

A recursive version works the same way, with the call stack in place of ours. But 6,666 open groups means 6,666 open calls, which is more than some languages allow by default.
