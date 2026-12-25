## Try orders until one fits

Go through the arrangements of `0` to `n` in order, and check each one against the letters. Return the first that fits.

This is always correct, but there are `(n + 1)!` arrangements, and each check costs up to `n` steps. The test with 8 letters already has 362,880 arrangements to try, and at the limit of 100,000 letters there is no hope of finishing. So it is far too slow.

## Take the smallest or largest free number

Keep two pointers, `lo = 0` and `hi = n`, which are the smallest and largest numbers not yet placed.

- For an `I`, place `lo` and move `lo` up by one. Every number still free is bigger than `lo`, so the next entry can be bigger. The step is safe.
- For a `D`, place `hi` and move `hi` down by one. Every number still free is smaller than `hi`, so the next entry can be smaller. The step is safe.

After the last letter, exactly one number is free, and `lo` equals `hi`. Place it at the end. This is O(n) time and O(n) space.

Take the letters `IDDI`. Start with `lo = 0` and `hi = 4`. The first letter is I, so place 0 and set `lo = 1`. The next two letters are D, so place 4, then 3, and set `hi = 2`. The last letter is I, so place 1 and set `lo = 2`. The list ends with the one free number, 2. The result is `0, 4, 3, 1, 2`.
<figure data-figure="every-order"></figure>
<figure data-figure="low-or-high"></figure>
