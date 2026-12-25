## Scan left to right

Two things can go wrong here. A character counts for more the further left it stands, and we start reading at the far left. Some characters are also not allowed in the given base.

### The direct way

In ordinary numbers, each place is worth 10 times the place on its right. In base 3 it is 3 times as much, so the places are worth 1, 3, 9, 27 and so on.

That gives a first method. Multiply each character's value by what its place is worth, then add everything up. For `1012` in base 3, that is 1 × 27 + 0 × 9 + 1 × 3 + 2 × 1 = 32.

If we work out each place's worth from scratch, a string of `n` characters takes up to O(n²) multiplications. Going from the right and reusing the last worth brings that down to O(n). But the worths themselves get out of hand. This string may start with thousands of zeros, and the place of the first one is worth far more than any fixed-size integer type can hold.

### Keep one total

We don't need the worths. Treat the characters read so far as a complete number, and keep its value in `total`.

When a new character arrives, it takes the last place. All the earlier characters move one place left. **Moving one place left makes each of them worth `base` times as much, so the whole total grows `base` times.** Then the new character adds its own value:

`total = total × base + value`

The picture below runs this on `1012` in base 3. Watch the first 1 start on the right and end under 27.

<figure data-figure="read-left-to-right"></figure>

### Check before adding

A character can be used only when its value is below the base. So before each sum, compare the two. If the value is not below the base, return -1 at once. The picture below reads `2A` in base 10.

<figure data-figure="check-first"></figure>

### Why it's correct

Before any character, the total is 0. Each step turns the correct total for the characters read so far into the correct total with one more. So after the last character, the total is the answer.

The check misses nothing, because every character is compared before it is used. One bad character is enough for -1, wherever it stands.

### Where near misses go wrong

A value equal to the base is already too big. The picture below shows a check that lets it through, on `12` in base 2.

<figure data-figure="equal-to-base"></figure>

Checking only the letters is wrong too. On `19` in base 8 it returns 17, but 9 is not below 8, so the answer is -1.

In base 1, only `0` can be used, so `1` gives -1.

### Cost

Each character takes one comparison, one multiplication and one addition, so the time is O(n). We keep only a few numbers, so the space is O(1).

When every character can be used, the total never goes down, so it never passes the answer. The answer is at most 1,000,000,000, which fits in 32 bits. Zeros in front keep the total at 0.
