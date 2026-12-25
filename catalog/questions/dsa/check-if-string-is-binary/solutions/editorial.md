## Scan each character

The rule is short, but the two answers don't need the same proof. One character can show that a string is not binary. No single character can show that it is.

The plain way is to read the whole string, count the characters that are not `0` or `1`, and return `true` if the count is zero. This is correct. It reads all `n` characters every time, even when the very first one is bad.

The count holds more than we need, because one bad character is as final as ten. **A bad character settles the answer the moment we read it, since no later character can repair it.** So read from left to right, return `false` at the first bad character, and return `true` only after the last one.

The picture below runs this on `"10201"`. Watch the two answers under the string, and the two characters that are never read.

<figure data-figure="stop"></figure>

The first two characters are allowed, and still nothing is settled. An allowed character speaks only for itself.

The next picture runs the same code on `"0101"`. There is no bad character here, so the walk has to reach the end.

<figure data-figure="reach-end"></figure>

### Why it's correct

If the code returns `false`, it has just read a character that is not `0` or `1`, so the string breaks the rule. If it returns `true`, it has read every character and each one was allowed. That is exactly what the statement asks.

### Near-misses

- **Saying yes to one allowed character.** Code that asks whether the string contains a `0` or a `1` returns `true` on `"1012"`. The `2` at the end makes the answer `false`.
- **Rejecting a zero in front.** The rule is about characters, not about how numbers are usually written. `"0101"` is binary, and so is `"0000"`.
- **Converting the string to a number.** A converter follows its own rules. Python's `int(bits, 2)` accepts `"-101"` and `"1010 "`, but the minus sign and the space are bad characters.

Compare each character with `'0'` and `'1'` themselves. A test for "is a digit" is too wide: it lets `9` through, and in some languages digits from other scripts too.

### Cost

Each character is read at most once, with two comparisons at most. That is O(n) time. Stopping early helps when a bad character comes soon, but a binary string is always read to the end, so the worst case stays O(n). Only the current character is kept, so the extra space is O(1).
