## One repeated letter, plus one extra letter when n is even

Any string that keeps the rule is accepted, so we may choose the letters. The hard part is finding one shape that works for every length.

### The slow way

Try strings of `n` letters one after another. Count the letters of each, and stop when every count is odd. There are 26 choices for each of the `n` characters, so for `n = 6` there are already 308,915,776 strings. A lucky order may stop early, but we can do without the search.

### What makes a count odd

**Join equal letters into pairs. A count is odd exactly when one letter is left without a partner.** So each letter we use must leave one without a partner.

The picture below does this for the second example, `n = 9`. Watch the last letter.

<figure data-figure="odd-length"></figure>

An odd number is always some pairs and one more. So for any odd `n`, one letter repeated `n` times is an answer. That includes `n = 1`, where the string is a single letter.

### When n is even

Now every `a` has a partner, so one letter alone cannot work. The picture below shows this on the first example, `n = 6`, and then mends it. Watch what happens when one `a` is taken away.

<figure data-figure="even-length"></figure>

### Why it's correct

An odd `n` gives one letter with a count of `n`, which is odd. An even `n` gives two counts, `n - 1` and 1. One less than an even number is odd, and 1 is odd.

The length is right too, because `n - 1` and 1 add up to `n`. The smallest even length is 2, which gives `ab`, so there is always at least one `a`. No length is left out.

### The traps

The first trap is to repeat one letter for every length. It passes all the odd tests, then fails on the test `even-length-trap`, where ten letters make five full pairs.

The second trap is to split an even length into two equal halves. The picture below shows why it looks right on 6 and fails on the test `twelve`.

<figure data-figure="two-halves"></figure>

### Cost

We check once whether `n` is odd, then write `n` letters. That takes O(n) time, and the string takes O(n) space. Nothing can be faster, because the answer itself has `n` letters. Against the slow way, it saves the whole search.
