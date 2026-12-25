## Do the steps in order, then move the zeros once

The rules are easy to read and easy to run in the wrong order. A step can change a value that the next step compares. And a zero that moves too early gives other values a new neighbour.

### The direct way

Start by doing exactly what the statement says. Work on a copy of `nums` and go from left to right. If two neighbours are equal, double the left one and set the right one to zero.

In the picture below, watch the zeros during the steps. They stay where they are, and they are compared like any other value.

<figure data-figure="merge"></figure>

There is nothing to speed up here. Each step looks at one pair, so `n` values take `n - 1` steps.

Moving the zeros is where time can be lost. One way is to swap each zero with its right neighbour until it reaches the end. A list of 2,000 values, half of them zeros at the front, then needs 1,000 × 1,000 swaps. That is a million swaps, and the count grows with n².

### Where each value ends up

We can skip the swaps, because each final place is known in advance. **A nonzero value's final place is the number of nonzero values before it.** They all stay in front of it, and no zero does.

So read the list once and add each nonzero value to the end of a second list. That list's length is the count we need. In the picture below, watch it grow only when the value read is not zero.

<figure data-figure="gather"></figure>

When everything is read, zeros fill the end until the list has `n` values again.

### Why this is right

Step `i` changes only places `i` and `i + 1`, and the next step starts at `i + 1`. So once step `i` is over, place `i` never changes again. This is also why a doubled value can't double twice in one pass.

The zeros move only after the last step. Two equal values that become neighbours then, like the two 8s in the picture, are not merged.

### Reading pairs from the input

A tempting version compares every pair in `nums` and writes to the copy. The picture below runs it on `nums = [3, 3, 3, 3]`.

<figure data-figure="input-pairs"></figure>

The second step should have seen the zero that the first one left. It saw an old 3 instead. A list of three already shows this: on `[2, 2, 2]` the answer is `[4, 2, 0]`, but this version returns `[4, 0, 0]`.

### Moving the zeros first

It also looks harmless to take the zeros out before the steps. The list gets shorter, and they end up at the back anyway.

<figure data-figure="zeros-out"></figure>

A zero between two values keeps them apart. On `[1, 0, 1]` the answer is `[1, 1, 0]`, but this version returns `[2, 0, 0]`.

### Cost

The steps look at `n - 1` pairs, and the second pass reads `n` values. That is O(n) time. The copy and the second list hold up to `n` values each, so the extra space is O(n).

If you may change `nums`, both lists can go. Do the steps in `nums` itself. Then write each nonzero value to the next free place at the front, and set the rest to zero. The extra space drops to O(1).
