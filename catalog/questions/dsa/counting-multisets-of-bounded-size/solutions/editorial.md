## Add one kind at a time

Only the counts matter here, not the order of picking. Multiplying `n` choices for each item counts A then B and B then A as two purchases. They are the same one.

So we go through the kinds in a fixed order instead. Take "at most `k` items from `n` kinds" and look at the last kind. A purchase has none of it, or at least one:

- **None of it.** What's left is at most `k` items from `n - 1` kinds.
- **At least one.** Set one aside. What's left is at most `k - 1` items from the same `n` kinds, because the last kind can be bought again.

No purchase is in both groups, and none is missed. So the count is the sum of two smaller counts.

We keep every count in a grid, one row for each number of kinds. This is dynamic programming. With no kinds or no items allowed, the only way is to buy nothing, so those boxes hold 1.

Step through the picture, which fills the grid for 2 kinds and at most 3 items. The blue box is "none of this kind". The orange box is "one of it, and one item fewer allowed".

<figure data-figure="grow"></figure>

The last box counts buying nothing too, so the answer is one less.

The trap is the second group. If you go to the row above after buying one, no kind can be bought twice. On `two-kinds-two` that gives 3, but the answer is 5.

There are `n × k` boxes and each takes one addition. That is O(n · k) time and O(n · k) space. Keeping one row and updating it in place cuts the space to O(k).

## Stars and bars with one product

A million additions is fast enough. But we only want the last box, and there is a way to get it directly.

"At most `k`" is the awkward part. So always lay out exactly `k` items, and let some of them be unbought. Put the items in a line, kind by kind, with a divider after each kind. Whatever comes after the last divider stays in the shop.

The picture shows one purchase as a line, then all of them.

<figure data-figure="as-lines"></figure>

Each purchase has one line, and each line is one purchase. So the answer is the number of lines of `k` items and `n` dividers, less the one that buys nothing. This is called stars and bars: the items are the stars and the dividers are the bars.

Now count the lines. Start with the `n` dividers and add one item at a time. A line with `n + i - 1` things in it has `n + i` places for item `i`. Multiply those, then divide by the orders of `k` items that look alike.

<figure data-figure="count-lines"></figure>

In general, the number of lines is the binomial coefficient C(n + k, k):

```text
(n + 1) × (n + 2) × … × (n + k)
-------------------------------
       1 × 2 × … × k
```

### Dividing under a modulus

The products get huge, so we reduce both after every step. But then plain division breaks. On `modulus-missed` it gives 4, and the answer is 709329437.

We multiply by the inverse of the bottom instead: the number that turns it back into 1. The modulus `p` = 10^9 + 7 is prime, and `k` is smaller than `p`, so the bottom is never a multiple of `p`. For such a number, Fermat's little theorem says that raising it to the power `p - 2` gives its inverse. Repeated squaring does that in about 30 rounds.

### Traps

- **One divider too few.** With `n - 1` dividers there is no place for unbought items. That counts purchases of exactly `k` items. On the first example it finds 4 lines, not 10.
- **Counting the empty purchase.** On `three-kinds-three` that returns 20, not 19.
- **A product that overflows.** In JavaScript, the last multiplication by the inverse passes what a plain number holds exactly. Use `BigInt` there.

### Cost

The loop does `k` rounds, and the inverse takes O(log p) more. That is O(k + log p) time, with a few numbers kept, so O(1) space.
