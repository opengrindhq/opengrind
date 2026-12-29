## Step back after each merge

One merge can start another. The new number may share a factor with the number before it, even when neither of its parts touched that number.

The direct way is to follow the rule by hand. Check neighbours from the left with their greatest common divisor, the largest factor they share. If it is 1, move on. If it is more, put their least common multiple in place of both, then step back one place, because the new number has a new neighbour to check.

The picture below runs this on the fourth example. Watch the lower row: each merge moves every number on its right.

<figure data-figure="step-back"></figure>

The answer is correct, and few pairs are checked. The slow part is the moving. With 100,000 copies of 2, every pair merges, and each merge moves all that is left of the list. That is O(n²) time, and O(n) space for the copy of the list.

## Merge each number against the finished values

Look at what the moving was for. It closed a gap in front of numbers we hadn't even reached.

So don't put them in the list yet. Bring the numbers in one at a time, and keep a separate list of finished values, in which every pair of neighbours is coprime. **A new number can only touch the last finished value,** because that one stands between it and all the others.

So for each number:

1. Compare it with the last finished value.
2. If they share a factor above 1, take that value off and merge the two. Compare the result with the value now at the end.
3. If they are coprime, or nothing is left to compare with, add the number to the end.

The picture below runs this on the same list, with 7 already in place. Watch what happens when 6 arrives. It shares nothing with 25, but it picks up a 5 from the 10 on the way, so 25 must merge too.

<figure data-figure="finished-values"></figure>

Every change happens at one end of the finished values. A list used that way is called a stack, and that end is its top.

### Why it is correct

The finished values start empty, so no two neighbours share a factor. A number joins only after a check says it and the top are coprime. The values under the top don't change. So the neighbours stay coprime after every step, and at the end no merge is left to make.

The order of the merges doesn't matter either. A least common multiple keeps every prime factor of both numbers. So if two neighbours share a factor, they still share it after either one merges with something else. No merge can cancel another.

### Two easy mistakes

**Merging only once.** An `if` in place of the `while` never checks the merged value again. The picture below runs that on `[2, 3, 6]`.

<figure data-figure="never-look-back"></figure>

**Multiplying before dividing.** The least common multiple is `top / shared * value`. With `top * value / shared`, the product of 100,000 and 50,000 doesn't fit in a 32-bit integer, so C++ and Java give a wrong answer. Dividing first keeps every step within the final limit.

### Cost

One number may merge many times. But each merge leaves one number fewer, so there are at most `n - 1` merges in the whole run. Each number also has at most one check that ends its merging. That makes fewer than `2n` checks.

Each check finds a greatest common divisor, which takes O(log V) steps for values up to `V`. The time is O(n log V). If nothing merges, the stack holds every number, so the space is O(n).
