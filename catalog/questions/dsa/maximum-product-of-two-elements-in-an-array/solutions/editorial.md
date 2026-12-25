## Try every pair

The best pair could sit anywhere in the list, and nothing marks its two positions.

The simplest way is to try them all. For positions `i` and `j`, work out `(nums[i] - 1) × (nums[j] - 1)` and keep the largest product. Starting `j` just after `i` means no position is paired with itself.

The picture below does this on the first example. Watch the lower row: four values already make six products.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. With 500 values there are 124,750 pairs, which is quick enough here. But the work is O(n²) time: twice the values means about four times the pairs. It takes O(1) space.

## Sort, then take the two largest

Swapping one value of a pair for a larger one never makes the product smaller.

The reason is in the limits. Every value is at least 1, so after subtracting one it is zero or more. Keep one side of the product and make the other side larger. The product grows, or stays at zero when the side we kept is zero.

The picture below starts from a poor pair and makes one swap at a time. Watch which value is crossed out at each step.

<figure data-figure="swap-up"></figure>

Every pair can climb this way until it holds the two largest values. So no pair beats them. Sort a copy of the list, and they are the last two values.

If the largest value appears twice, both copies are taken. They sit at different positions, so that is allowed.

### Cost

Sorting takes O(n log n) time. The code sorts a copy, so the space is O(n).

## Keep the two largest in one pass

Sorting puts every value in order, but we read only two of them. One pass can find those two.

Keep two slots: `best` for the largest value so far, and `second` for the next largest. Each new value has three cases:

- **Larger than `best`.** It takes the `best` slot, and the old best moves down to `second`.
- **Not larger than `best`, but larger than `second`.** It takes the `second` slot.
- **Neither.** Skip it.

The picture below reads the first example. Watch the grey floor, drawn as high as the second slot. A value must stand taller than the floor to get a slot.

<figure data-figure="keep-two"></figure>

### Why nothing is lost

When a value is skipped or pushed out, two values at least as large are already in the slots. The slots never go down, so that value is never needed again. At the end they hold the two largest values.

Both slots start at 0, which is below every allowed value. There are at least two values, so both slots are always filled by the end.

### The near-misses

- **Dropping the old best.** On `[2, 9]`, the 9 takes the `best` slot. If the 2 isn't moved down, `second` is still 0 and the code returns -8. The answer is 8.
- **Refusing a tie.** On `[8, 3, 8, 5]`, the second 8 is not larger than `best`, but it must still take the `second` slot. Code that skips it pairs 8 with 5 and returns 28. The answer is 49.

### Cost

Each value takes at most two comparisons, so this is O(n) time. Two slots are kept however long the list is, so it is O(1) space.
