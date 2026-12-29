## Count matching pairs on each side of every centre

One palindrome is easy to check. The trouble is how many ways there are to pick five positions, and that every way counts.

The plain method tries them all: pick five positions, read the digits, compare both ends. A string of 10,000 digits has about 8.3 × 10^17 ways to pick five. That is O(n⁵) time, so we have to count palindromes without visiting each one.

### Fix the middle

Write the five digits as `a b c b a`. The middle `c` can be any digit, since it only has to match itself. The two digits before it spell `a b`. The two after it must spell `b a`, the same pair in reverse.

So fix one position as the middle and look at its two sides. The picture below does this for `7787887` with position 3 in the middle. It follows one pair, 78, and its mirror, 87.

<figure data-figure="one-middle"></figure>

The two sides share no positions, so any pick on the left goes with any pick on the right. We don't need the picks themselves. We need two counts, and we multiply them.

There are only 10 × 10 = 100 pairs of digits. For each middle, multiply the two counts for every pair and add up the results.

### Count the pairs before each position

Recounting the pairs for every middle would be slow again. One read from the left gives them all.

Keep how many times each digit has been seen. When a new digit `d` arrives, it ends a new pair with every earlier digit. If 7 was seen three times, a new 8 makes three new 78 pairs. So we add the seen counts to the pairs that end in `d`.

In the picture below, watch the order inside a step. The counts are saved for the position first, and its own digit is added after. The saved row must hold only pairs that lie fully before it.

<figure data-figure="pairs-before"></figure>

### Try every middle

Now read from the right in the same way, counting the pairs after the middle. At each position, both sides are known, so we multiply and add. After its turn, the middle joins the right side. There it is the first digit of a new pair with every digit after it.

<figure data-figure="every-middle"></figure>

The middles at positions 4, 3 and 2 give 2, 4 and 1. The answer is 7.

### Why the count is right

Every palindrome has exactly one middle position, so it is counted at that middle and nowhere else. There, its left pick and its right pick are joined once, in the row of its own pair. Nothing is missed and nothing is counted twice.

Three slips break this:

- Matching 78 with 78 instead of 87 asks for `a b c a b`, which is no palindrome. On `15651` that gives 0, not 1.
- Adding a position's own digit before saving its row lets the middle be used twice. On `15651` that gives 2.
- Counting different digit strings instead of positions gives 1 on `000000`, not 6.

The count also has to be reduced modulo 10^9 + 7. In C++ and Java, use 64-bit integers for the counts: one product can already pass the 32-bit limit.

### Cost

Each position updates 10 counts on each read, saves 100 counts and multiplies 100 pairs. That is a little over 200 steps for each position, whatever the digits are, so the time is O(n × 100), linear in the length. The saved rows take O(n × 100) space.
