## Try both letters in every slot

One added letter can go in many places, and it can be either of two letters. It isn't clear which choice makes the most copies of the pattern.

The simplest way is to try them all. A text of `n` letters has `n + 1` slots: before each letter, and after the last one. Put each of the two letters into each slot, count the copies in the new text, and keep the largest count.

The picture below does this for the fourth example, `baabca` with the pattern `ab`. Watch the two rows of the grid fill up. The counts for an added `a` never rise as the slot moves right. The counts for an added `b` never fall.

<figure data-figure="every-slot"></figure>

It is correct, because no choice is skipped. But counting one text takes a pass over all its letters, and there are `2(n + 1)` texts. That is O(n²) time, and O(n) space for the new text. With 100,000 letters it is about 20 billion letters read.

## Count the matches in one pass, then add the bigger letter count

The grid shows two patterns. An added `a` did best at the front, and an added `b` did best at the end. Let's see why, in two parts: the copies already there, and the new ones.

### The copies already there

Adding a letter never changes the order of the others. So every copy the text already had is still there, and we can count those once.

Read the text from left to right and keep a count of the `a`'s passed. Each `b` ends one copy with every `a` before it, so it adds that whole count at once. No pair has to be visited by itself. This is a running count, often called a prefix count.

<figure data-figure="count"></figure>

### The new copies

Every new copy uses the added letter.

- A new `a` pairs with the `b`'s after it. At the very front, that is every `b`.
- A new `b` pairs with the `a`'s before it. At the very end, that is every `a`.

No other slot can beat these, because a letter can't pair with more than all of them. So only two choices are left to compare.

<figure data-figure="two-ends"></figure>

The answer is the copies already there plus the larger of the two letter counts.

### Two traps

**Adding the more common letter.** It sounds right, but an added letter pairs with the *other* letter. In `aab`, the more common `a` gains only 1, for the single `b`, and gives 3. A `b` at the end gains 2 and gives 4.

**A pattern with the same letter twice.** For `cc`, every `c` is both the first and the second letter. The code checks for the second letter before it counts the first, so a `c` pairs only with earlier ones. Swap those two checks and each `c` also pairs with itself. On `ccc` that returns 9 instead of 6.

### Cost

One pass does constant work per letter, so this is O(n) time. Three counts are stored, so it is O(1) space.

The total can be large. With 100,000 equal letters it is about 5 billion, which doesn't fit in 32 bits. C++ and Java need a 64-bit integer for it.
