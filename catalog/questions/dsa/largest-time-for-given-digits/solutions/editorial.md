## Try every arrangement

A larger digit in front looks better, but the clock may not allow it. The hour stops at 23 and the minute at 59. So how do we know which digit goes where?

We don't have to know. Four digits go into four slots. There are 4 choices for the first slot, 3 for the next, then 2, then 1. That makes 4 × 3 × 2 × 1 = 24 arrangements, also called permutations. We can build all of them and keep the latest valid time.

### Check the 24 arrangements

In each arrangement, the first two digits are the hour and the last two are the minute. It is a valid time only if the hour is at most 23 and the minute is at most 59. The picture below checks the digits of example 1. Watch which part fails in each row.

<figure data-figure="arrangements"></figure>

### Keep the latest

Write each valid time as text, with two digits for the hour and two for the minute. Then the larger text is the later time. Text is compared from the left, so the hour decides first. The minute matters only when the hours match. A clock works the same way.

An empty string is smaller than any time. So start with one, and replace it whenever a valid time is larger. The picture below does this with example 2, because there the latest time is not the first one we meet.

<figure data-figure="keep-latest"></figure>

If no arrangement is valid, the empty string is still there at the end, and that is what we return. Example 3 has only sixes and sevens, so no hour can start.

### Why it is correct

Any time the digits can write is one of the 24 arrangements. We check them all and drop only the ones no clock shows. So the latest valid time is among those we compare.

The code picks positions, not values, and the four positions must differ. That way 6, 0, 0, 6 may use both zeros and both sixes. Equal digits make the same time more than once, which changes nothing.

### Where shortcuts go wrong

It is tempting to skip the search and place the largest digits first. The picture below does that with the digits of example 2.

<figure data-figure="largest-first"></figure>

Taking the largest digit that fits each slot fails too. With 2, 0, 6, 6 it takes 2, then 0, and is left with 66 for the minute. That is not valid. The answer is 06:26, which starts with the smaller digit.

Two small slips also cost the answer:

- **Allowing minute 60.** From 6, 0, 0, 6 it returns 06:60, which looks later than 06:06 but is on no clock.
- **Dropping a leading zero.** From four zeros it returns 0:0, not 00:00. It breaks the comparison too: 9:10 is larger text than 19:00, though it is earlier.

### Cost

This is already the brute force, and there is nothing worth saving. The four loops make 4 × 4 × 4 × 4 = 256 passes, and 24 of them use four different positions. Those counts never grow, so it is O(1) time. We keep only a few short values, so it is O(1) space.
