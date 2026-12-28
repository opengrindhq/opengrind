## Search the totals you can reach

Every number may be picked any number of times, added or taken away. So there are endless choices of picks, and we can't try them all. We need a way to try only a few.

Think of a pick of 3 as adding the number three times, and a pick of -2 as taking it away twice. Any choice of picks is then a list of single moves, and the order of the moves is up to us. So use this order: when the total is above 0, take a number away. Otherwise, add one.

With this order the total never goes above `V`, the largest number, or below `-V`. And if the picks end at 1, the right kind of move is always there. A total above 0 with only additions left could never come back down to 1.

So start at 0, follow these moves, and visit each total once. This is breadth-first search. The picture below runs it on `nums = [6, 9, 15]`. Watch where the blue totals fall.

<figure data-figure="every-total"></figure>

There are about `2V` totals and `n` moves from each. That is O(n × V) time and O(n + V) space. With numbers up to a billion, it is far too slow.

But look at the last step. The totals are 3 apart, and 1 sits in a gap.

## Fold the greatest common divisor across the array

The totals came out evenly spaced. So find the gap between them without visiting them. The array is good exactly when that gap is 1.

**A number can be swapped for what is left of it.** Take 9 and 6. Since 9 - 6 = 3, the 3 is itself a total we can make. And 3 + 6 gives the 9 back. So 6 and 3 make exactly the same totals as 6 and 9, with smaller numbers.

Keep swapping until nothing is left over. One number remains, and one number makes only its own multiples. That number is the gap. The next number in the list then joins it, and we cut again. The picture below does this for `nums = [6, 9, 10]`.

<figure data-figure="swap"></figure>

This cutting is **Euclid's algorithm**. The number it ends on is the **greatest common divisor**, or gcd: the largest number that divides both.

Now step back and watch the gap itself. In the picture below, each row shows the totals for one gap. Only the last row holds 1.

<figure data-figure="spacing"></figure>

### Why it is correct

No swap gains or loses a total. So the whole array makes the same totals as the one number left at the end: its multiples. The number 1 is a multiple of 1 only, so the array is good exactly when 1 is left.

For `[6, 9, 10]` the swaps even give the picks. We had 3 = 9 - 6 and 1 = 10 - 3 × 3. Put together, 1 = 3 × 6 - 3 × 9 + 1 × 10. That such picks always exist for the gcd is known as Bézout's identity.

### Two numbers are not enough

It is tempting to look for two numbers whose gcd is 1. Finding such a pair does prove the array is good. Not finding one proves nothing, as `nums = [6, 10, 15]` shows below.

<figure data-figure="pairs-only"></figure>

Every pair shares a divisor, but a different one each time. No number above 1 divides all three. So carry the gcd of everything seen so far, not of two numbers at a time.

### Cost

Each number joins with one run of Euclid's algorithm. Every two cuts at least halve the larger number, so a run takes O(log V) steps and the whole array O(n log V). In practice it is close to one pass, because the running value only ever shrinks. We store a few numbers, so the space is O(1).
