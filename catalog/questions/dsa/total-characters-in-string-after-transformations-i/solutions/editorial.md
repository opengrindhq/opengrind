The rule for one step is short. What's hard is that the string keeps growing, and faster and faster. Every `z` leaves an `a` and a `b`, and both of those become `z` again later.

## Rewrite the string at every step

The plain way is to do what the question says. Read every letter, write the next string, and repeat `t` times. Then count the letters.

The picture below does this for `yz` and two steps. Watch which letters make the string longer.

<figure data-figure="rewrite"></figure>

Only a `z` adds a letter, and no letter ever looks at its neighbours.

It is correct, but the string gets far too long. A `z` can double about every 25 steps. After 100,000 steps, the length of the string has more than a thousand digits. Taking the modulus doesn't help, because it shortens the count and not the string. The cost is up to O(n · 2^(t/25)) in both time and space.

## Length table for one z

We never need the letters, only how many there are. And since letters don't affect each other, we can follow each one by itself.

Start with a single `z`. It splits on its first step. The `a` needs 25 more steps to be a `z` again, and the `b` needs 24. So **a `z` turns into two later `z`s, each with fewer steps left.** If we already know how long those two get, we add the two lengths.

Let `ways[i]` be the number of letters one `z` becomes in `i` steps. It is 1 for no steps, and 2 from step 1 to step 25. After that:

`ways[i] = ways[i - 26] + ways[i - 25]`

The picture below fills the end of this list for 28 steps. Watch the two lower `z`s: each has the colour of the number it reads.

<figure data-figure="one-z"></figure>

Later numbers read these in turn. `ways[51]` adds `ways[25]` and `ways[26]`, which is 2 + 3 = 5. Building an answer from smaller answers already stored is called dynamic programming.

### From one z to the whole string

Any other letter stays one letter until it becomes a `z`. After that it grows like any `z`, with the steps that are left. So its length is one lookup in the list.

Equal letters end up equally long, so count each letter once and multiply. The picture below does this for `jazzy` and 28 steps.

<figure data-figure="add-up"></figure>

One case is left. With few steps, some letters never become a `z`, so there is no place in the list to read. Each of them is still one letter. The picture below shows this for `mzd` and one step.

<figure data-figure="too-far"></figure>

### Why it's correct

Every letter in the final string comes from exactly one letter of `s`, so adding the lengths counts each letter once. For a `z`, the first split gives exactly two parts, and both read numbers that are already final.

A common mistake is to count only the `z`s that are in `s` at the start. On `ab` with 25 steps it gives 2. But the `b` becomes a `z` on step 24 and splits on step 25, so the answer is 3.

Take the modulus at every addition. Left to the end, the numbers overflow long before step 100,000 in most languages.

### Cost

Filling the list takes one addition for each step, and counting reads the string once. The last loop looks at 26 letters. That is O(n + t) time, and O(t) space for the list.
