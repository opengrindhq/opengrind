## Stack of saved totals

Without parentheses, this is one running total. The hard part is a minus in front of a group: it changes everything inside, and you meet it before you know what the group is worth.

One way is to find an innermost group, work it out, and write its value back into the string. Then search again. That is correct once you handle the signs, but every group means another pass over the string. With `n` characters and many groups, that takes O(n²) time. We want to read the string once.

### One total, one sign, one number

Start with no groups, as in the first example, `10 - 4`. Three values are enough:

- `total`: what has been added up so far.
- `sign`: 1 or -1, for the number that comes next.
- `number`: the number being read. Each digit makes it `number × 10 + digit`.

A `+` or `-` ends the number. Add `sign × number` to the total, then set the sign for what comes next. The last number has no operator after it, so the code adds it after the loop.

<figure data-figure="no-groups"></figure>

### What a group has to remember

From outside, a finished group is just one number. To add it, we need only two things from before it opened: the total so far, and the sign in front.

So at a `(`, save the total and the sign, and start again with total 0 and sign 1. At the matching `)`, work out the group's value and use the saved pair: `before + front × group`.

The picture below runs this on `1-(2+3)`. Watch the saved pair: it waits on the stack, in blue, while the group is read. When the group ends, it comes off, in green.

<figure data-figure="one-group"></figure>

### Groups inside groups

Several groups can be open at once. The one that opened last must end first, so its saved pair is needed first. A stack gives exactly that: you add and take only at the top.

The picture below runs the fourth example. Two pairs wait, and each `)` takes the one on top.

<figure data-figure="nested"></figure>

This example also starts with a minus, which needs no special case. No number stands before it, so it adds nothing and only sets the sign.

### Why it is correct

`total` always holds the value of the current group so far, without the number still being read. An operator keeps that true, because it adds a finished number with its own sign.

A `)` keeps it true too. It puts back the total of the group outside, with the finished group added as one number. When the string ends, no group is open, so the total and the last number make the answer.

### Two slips

**Saving the total but not the sign.** The picture below runs `1-(2+3)` again. The group is worth 5 and must be subtracted, but this version adds it and returns 6. The answer is -4.

<figure data-figure="lost-sign"></figure>

**Taking each digit as a number.** On `100-99+1`, that reads 100 as 0 and 99 as 9, and returns -8. The answer is 2.

### Cost

Each character is read once and does constant work, so this is O(n) time. The stack holds one pair for each group open at that moment. If the string is almost all nested groups, that is O(n) space.
