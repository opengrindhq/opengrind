## Split on the separator and check each part

Nothing here is hard to compute. What's hard is accepting no string that is slightly wrong: a dot too many, a zero in front, a `g` among the hex digits.

So don't read the string as a whole. Ask two plain questions. How many pieces does it have? Does every piece keep its rules?

### Count the pieces first

Cut the string at every dot. IPv4 needs exactly 4 pieces. If the count is right, check the pieces. If not, or if a piece fails, cut the original string at every colon. IPv6 needs exactly 8.

The cut must keep empty pieces. `1.2.3.4.` ends with a dot, so it has 5 pieces, and the last is empty. That is one too many. The picture below runs a wrong version that throws the empty piece away.

<figure data-figure="lost-piece"></figure>

Java's plain `split` makes this mistake: it drops empty pieces at the end. The Java code passes `-1` to keep them.

### Check each IPv4 part

With four parts, each must keep three rules:

- It is 1 to 3 characters, all digits.
- It has no extra zero in front. The part `0` itself is fine.
- Its value is at most 255.

The picture below runs the first example. Each step fills one row.

<figure data-figure="four-parts"></figure>

The zero rule is the easy one to miss. As a number, `00` is 0, which is in range. But an address allows only one way to write each number. The picture below runs the third example, `1.2.3.04`. Compare its last part with the `0` above.

<figure data-figure="broken-part"></figure>

The length rule has a second job. It runs before the part is turned into a number, so an empty or very long part can't crash that step.

### Check each IPv6 group

A group keeps only two rules: 1 to 4 characters, and every one a hex digit. Zeros in front are allowed, and any value that fits in four digits is fine.

So `2001`, `db8` and `0` in the second example are all good groups.

Checking the length alone is not enough. The picture below runs a version that does only that.

<figure data-figure="not-hex"></figure>

### Why it is correct

The code returns `"IPv4"` only after the count and every part's rules hold. Those are all the rules the task gives for IPv4. The same is true of `"IPv6"`. Anything left over broke a rule of both kinds, so it is `"Neither"`.

The order of the two tests doesn't matter. An IPv4 part can't hold a colon and an IPv6 group can't hold a dot, so no string passes both.

### Cost

Let `L` be the length of the string. Each cut reads every character once, and each check reads a piece once. That is O(L) time. The pieces are copies of the string's characters, so the space is O(L).
