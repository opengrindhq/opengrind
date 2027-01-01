## Walk back to the partner

An opening bracket is easy to number. Count the `(` as you read, and each one gets the next number. A `)` is harder: it must repeat its partner's number, and the partner may be far to the left.

Which bracket is the partner? Everything between two partners is made of complete pairs. So from a `)`, walk left and pass every bracket that already has a partner. The first one without a partner is the match.

The picture below runs this on the fourth example. Watch the grey brackets, which are paired already. The brackets at positions 4 and 7 both have to walk past some of them.

<figure data-figure="walk-left"></figure>

This is correct, but it walks past the same brackets again and again. Take 50,000 `(` followed by 50,000 `)`. Each `)` walks past all the pairs inside its own, and the walks add up to about 2.5 billion steps. That is O(n²) time. The list of paired brackets takes O(n) space.

## Number on open, match with a stack

The walk only ever looks for one thing: the last opening bracket that is still waiting. So keep the waiting ones, and nothing else.

We don't even need their positions. A `)` only copies a number, so keep the numbers. When a pair opens, put its number on top of a pile. When a `)` comes, the top of the pile is the number it needs. Write that number and take it off.

A pile where you add and take only at the top is called a stack. The picture below runs it on the same string. Watch position 5: pairs 3 and 2 have closed, and the new pair gets 4, not an old number again.

<figure data-figure="pile"></figure>

### Why it's correct

Pairs never cross. A pair that opens inside another one must close before it. So among the waiting pairs, the one that opened last always closes first, and its number is on top.

The numbers themselves come from a counter that moves only at a `(`, and never goes back. So pairs are numbered in the order they open.

### The trap: counting at the closing bracket

It is tempting to number a pair when it is complete, at its `)`. Both brackets then share a number, so the result looks fine. But the count follows the order of closing. The picture below shows it going wrong on the same string.

<figure data-figure="count-closings"></figure>

The outer pair opens first and closes last, so it gets 4 instead of 1. The test `nested-then-flat` catches the same mistake.

### Cost

Each bracket is read once. Each number goes on the pile once and comes off once. That is O(n) time. The pile holds at most one number for each pair, and the answer holds one for each bracket, so it is O(n) space.
