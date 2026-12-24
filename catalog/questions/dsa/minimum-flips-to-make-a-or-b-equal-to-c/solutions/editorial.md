## Write out the digits and compare columns

There are many ways to change `a` and `b` so that their OR is `c`. Trying them all is hopeless. We need to know which flips we can't avoid.

Write the three numbers in binary, one above the other, with zeros in front so their digits line up. Bitwise OR works on one column at a time: its digit depends only on the two digits above it. So a flip in one column never changes another. We can find the cheapest fix for each column and add them up.

What does one column cost?

- **`c` has a 0.** Both digits must end as 0, so every 1 is flipped. That costs 0, 1 or 2.
- **`c` has a 1.** One 1 is enough. If `a` or `b` has it already, the cost is 0. If neither does, flip either one, for a cost of 1.

The picture below runs this on the fourth example, `a = 35`, `b = 19` and `c = 26`. Every case comes up. Watch the bottom row, where each column's cost is filled in.

<figure data-figure="columns"></figure>

### Why it is correct

In each column we counted the fewest flips that give the right digit. Columns don't affect each other, so no plan can do better in one column by spending more in another. The sum is the fewest flips overall.

### The trap

It is tempting to count the columns where `a OR b` differs from `c`, one flip each. But a column can need two flips, when both digits are 1 and `c` has a 0. On `a = 3`, `b = 3`, `c = 1` that count gives 1, and the answer is 2. The test `both-ones-cleared` catches it.

### Cost

A value up to 10^9 has at most 30 binary digits, so there are at most 30 columns. That is O(1) time. The three texts hold at most 30 digits each, so the space is O(1) too.

## Count the flips for each bit

The rule for a column is already the best there is. What we can drop is the texts: a number's digits can be read straight from the number.

`>>` moves the digits of a number to the right, and the ones that pass the end are dropped. So `a >> i` puts digit `i` of `a` last, counting from 0 at the right. Then `& 1` keeps only that last digit. In code, `(a >> i) & 1` is the digit we want, and the same works for `b` and `c`. JavaScript can also do it by dividing by a power of two, as the code here does.

How far must `i` go? Stopping when nothing is left of `c` looks natural. The picture below tries that on the same numbers. Watch the column on the far left.

<figure data-figure="stops-early"></figure>

The 1s of `a` and `b` can sit above every 1 of `c`, and those must be flipped too. The test `one-high-bit` catches this mistake: on `a = 8`, `b = 1`, `c = 1` the short loop returns 0, and the answer is 1.

So the loop always covers 30 places, enough for any value up to 10^9. In a place above all three numbers, every digit is 0 and the cost is 0. The extra passes do no harm.

### Cost

The loop makes 30 passes, whatever the input. Each does a few steps, so this is O(1) time. It keeps one count and three digits, so it is O(1) space.
