## Scan a list of leftovers

Some decimals end and some repeat forever. Seeing the same digit twice doesn't tell you which one you have.

Start as you would on paper. For 7 ÷ 12, the whole part is 0 and 7 is left over. To get the next digit, multiply the leftover by ten and divide again: 70 ÷ 12 is 5, with 10 left over. Doing this once per digit is called long division, and the amount left over is the remainder.

Look at what each digit is made from: only the leftover and the denominator, and the denominator never changes. So when a leftover comes back, the same digits follow it again, in the same order, forever.

That gives a simple method. Keep a list of every leftover so far. After each digit, scan the list for the new leftover. If it is there, the repeat starts at the digit that leftover first made.

The picture below divides 22 by 7. The whole part is 3, and each column at the top makes one digit. The grid shows the scans: each new leftover is compared with every earlier one.

<figure data-figure="scan"></figure>

The other way out is a leftover of zero. Then the decimal ends, as -50 ÷ 8 does below.

<figure data-figure="ends"></figure>

The method is right, but each scan is one longer than the last. For an answer of L digits that is O(L²) time and O(L) space. At 10,000 digits it is about 50 million comparisons. We only want to know one thing about a leftover: where did it first appear?

## Keep a map of leftovers

A hash map answers that in one lookup. Store each leftover with the position of the digit it makes, before making that digit.

Then the loop is short. While the leftover is not zero and not in the map, save it, make a digit, and take the new leftover. The picture below runs this on 7 ÷ 12. Watch the last step, where 4 leaves 4 again.

<figure data-figure="lookup"></figure>

The map gives position 2 for the leftover 4. So the parenthesis opens before digit 2, and 5 and 8 stay outside: `0.58(3)`.

### Why it always stops, in the right place

A leftover is always smaller than the denominator, so there are only so many different ones. Sooner or later it is zero, or one comes back.

We stop at the first leftover that comes back. No leftover came up twice before it, so the block starts as early as it can and is as short as it can be.

Comparing digits instead goes wrong. On 1 ÷ 300 the first two digits are both 0, but the leftovers above them differ.

<figure data-figure="equal-digits"></figure>

### Signs and limits

Work out the sign first, then divide the absolute values. The answer is negative when exactly one input is negative, so 7 ÷ -3 is `-2.(3)`. Return `"0"` for a zero numerator before looking at signs.

If nothing is left over after the whole part, return it without a point.

The smallest 32-bit integer has no positive twin in 32 bits. Ten times a leftover can overflow too. Use a 64-bit type for both.

### Cost

Each digit takes one division and one lookup, constant time on average. That is O(L) time for an answer of L digits. The map and the digits take O(L) space.
