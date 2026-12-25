## Replace every dot

Some characters of the address must change and the rest must not. So we need a rule that tells them apart.

The rule needs only the character itself. A dot becomes `[.]`. A digit stays the same. The numbers in the address play no part, so there is no reason to split them out or work out their values.

That gives one loop. Read the address from left to right and build a new text, `out`. For each character, write one piece: `[.]` for a dot, or the character itself for a digit.

The picture below runs this on `10.0.0.1`. Watch the lower row: each piece stands straight below the character it came from.

<figure data-figure="one-pass"></figure>

### Why it is correct

Every character is read exactly once, and its piece goes on the end of `out`. So no dot is missed, no dot is wrapped twice, and the order stays the same.

### Mistakes to avoid

**Looking at the numbers.** A pattern such as "two or more digits, then a dot" seems to describe a part of an address. On `10.0.0.1` it returns `10[.]0.0.1`. The last two dots follow a single digit, so the pattern skips them.

**Changing the address while searching it.** Suppose you find the first dot, wrap it, and search again from the start. The text `[.]` still holds a dot, so the search finds the same one every time and never ends. Reading `address` and writing `out` keeps the two apart.

### With a library call

Most languages can do this in one line, and it is fine to use it. In Python, `address.replace(".", "[.]")` replaces every dot. Know what your language's call does, because two versions go wrong:

- In JavaScript, `replace` with a plain string changes only the first match. Use `replaceAll`, or split on the dots and join with `[.]`.
- In a regular expression, a bare `.` matches any character, so the digits would be replaced too. In Java, `replaceAll` takes a regular expression and `replace` takes plain text.

An interviewer may still ask for the loop, so be ready to write it.

### Cost

Call the length of the address n. Each character is read once and gives at most three characters, so the time is O(n). The new text has the n old characters and two brackets for each of the three dots. That is n + 6 characters, so the space is O(n).

Collect the pieces in a list or a string builder and join them at the end. In some languages, adding to a plain string copies it each time. An address has at most 15 characters, so you won't notice here, but you would on a long text.
