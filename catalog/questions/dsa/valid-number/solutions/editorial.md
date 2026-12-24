## One pass with flags for what has been read

A character on its own is neither right nor wrong. The dot in `12.5` is fine, and the same dot in `2e1.` is not. What decides is what came before it.

A first idea is to let the language try: convert the string to a float, and return `true` if that works. But the language has its own rules. Python's `float` also takes `Inf`, which is not a number here. So we check the rules ourselves.

We could cut the string at the letter `e` and check the two halves. That works, but both halves need nearly the same check. One pass can do it all if it remembers three facts, or flags:

- **`seen_digit`**: this part has a digit. The part before `e` and the part after it each need one.
- **`seen_dot`**: a dot has been read.
- **`seen_exp`**: the letter `e` or `E` has been read.

These flags, and a look at the character just before, say what may come next:

- A digit may always come.
- A sign may come only first, or right after `e`.
- A dot may come if there has been no dot and no `e`.
- An `e` may come if this part has a digit and there has been no `e`.
- The string may end if this part has a digit.

Anything else, such as the letter `x`, is refused.

The picture below reads the third example. The three rows are the flags after each character. Watch the boxes underneath: each flag that changes crosses something out or lets it back in.

<figure data-figure="scan-a-number"></figure>

### Clear the digit flag at e

Two flags only ever turn on. `seen_digit` also turns off, at the letter `e`. The exponent is a new part, so it needs a digit of its own.

The picture below reads the second example, `5e`. No character is refused, yet the answer is `false`.

<figure data-figure="ends-too-soon"></figure>

So the last line returns `seen_digit`, not `true`. The same line catches a lone sign, a lone dot and `9e+`.

It doesn't ask for a digit at the very end. In `8.` the last character is a dot, and that is a number: the part has its digit.

### Stop at the first refused character

When a character isn't allowed, return `false` at once. No later character can put it right. The picture below reads the last example, `2e1.`.

<figure data-figure="refused"></figure>

A dot test that looks only at `seen_dot` lets this string through, since its dot is the first one. It must check `seen_exp` too.

### Why it is right

There is only one way to split a string into its parts: the first `e` ends the first part. The flags hold everything a rule asks about the parts read so far. Each rule about order is checked when its character arrives. The one rule left, that a part needs a digit, is checked where the part closes: at the `e`, and at the end of the string.

Reading in order and keeping a small, fixed memory of what came before is called a state machine.

### Cost

Each character gets a few tests, so the time is O(n) for a string of length `n`. Three flags and a position take O(1) space.
