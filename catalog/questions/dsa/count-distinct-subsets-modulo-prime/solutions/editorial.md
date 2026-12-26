## Try every choice of positions

The empty choice and every single position are always valid. What makes the counting hard is the equal values, which can't be picked together.

The simplest way is to check every choice. Each position is taken or left out, so `n` positions give 2ⁿ choices. For each one, look at its values and count it if none is there twice.

The picture below does this for the first example, `[2, 2, 3]`. Watch the two columns that get red under them: both take 2 twice.

<figure data-figure="every-choice"></figure>

This is correct, because every choice gets checked. But each extra position doubles the work. With 20 positions there are about a million choices, and the list can hold 100,000.

Checking one choice reads up to `n` values, so the time is O(n · 2ⁿ). It holds one choice at a time, which is O(n) space.

## Settle one group at a time

Put the positions that hold the same value in one group. A valid choice takes none of a group's positions, or exactly one of them. So a group of `c` positions gives `c + 1` options.

What you do in one group never limits another, because their values differ. So **the options multiply**, and we never list a choice at all.

That needs two passes. The first counts the size of each group in a map. The second starts `ways` at 1, for the empty choice, and multiplies it by `c + 1` for each group.

The picture below runs both passes on the same list. Watch the grid in the last two steps: each group turns every choice so far into several.

<figure data-figure="by-group"></figure>

### Why nothing is missed

A valid choice makes one option in every group, and those options give back exactly that choice. So each valid choice is counted once. A choice with two equal values has no box in the grid, so it is never counted.

### Three slips to avoid

A set of the values looks like enough: each one is left or taken, so the answer would be 2 to the number of different values. The picture below runs that on the same list.

<figure data-figure="one-copy"></figure>

On the test `ten-ones`, it returns 2. The answer is 11: take nothing, or any one of ten positions.

Don't drop the `+ 1`. Multiplying by `c` alone forgets the option of taking none. On `single-element`, that returns 1, and the answer is 2.

Take the modulus after every multiplication, not once at the end. With 64 different values the product is 2⁶⁴, which is too big for a 64-bit integer. The test `sixty-four-distinct` catches this in C++ and Java, and `all-distinct-large` catches it in JavaScript. Python's integers don't overflow, but the product would grow very long.

### Cost

One pass reads the list, and one goes over the groups. There are never more groups than positions, so the time is O(n). The map holds one count for each group, so the space is O(n) when every value is different.
