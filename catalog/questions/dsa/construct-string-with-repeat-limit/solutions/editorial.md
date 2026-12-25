## Largest letter first, with a break letter when it hits the limit

Without the limit, this is a sort: write the letters from largest to smallest. The limit is what's hard. A letter with too many copies has to stop, and something else must go in before it can carry on.

The brute force builds every valid string and keeps the largest. The number of strings explodes: ten different letters can be ordered in more than three million ways.

We don't need to compare whole strings. **The first place where two strings differ decides which is larger.** So fill the places from left to right, and give each one the largest letter allowed there. Nothing that comes later can make up for a smaller letter now.

Start with the largest letter, and write as many copies as the limit allows. If copies are left, some other letter must go in between. Call it the **break letter**. What happens after it?

One rule moves on to the next letter. The picture below runs it on two a's and four b's, with a limit of 2. Watch the pile of b.

<figure data-figure="no-return"></figure>

It builds `bbaa` and leaves two b's unused. But a single break letter is enough to let b carry on. Below, the same letters again, going back to b.

<figure data-figure="go-back"></figure>

That builds `bbabba`, which wins at the fourth letter: b against a.

### Which break letter?

It is tempting to spend the smallest letter and save the better ones. The picture below tries that on three a's, three b's and three c's, with a limit of 1.

<figure data-figure="smallest-between"></figure>

It builds `cacacbab`. The second letter could have been b. So the break letter follows the same rule as every other place: take the largest letter allowed.

<figure data-figure="largest-between"></figure>

This builds `cbcbcba`. It is one letter shorter, and still larger, because b beats a at the second letter.

### Why it's correct

Take any other valid string, and find the first place where it differs from ours. Up to there the two are the same, so the same letters are left and the same letter may be at its limit. We wrote the largest letter allowed at that place, so the other string has a smaller one, or has already ended. Either way ours is larger. We stop only when no letter can be added, so no string can carry on past ours.

Taking the best choice at each place, and never undoing it, is called a greedy algorithm.

### Edge cases

- Only one letter: `aaaaa` with a limit of 2 gives `aa`. There is no break letter, so the other copies stay out.
- A limit that is never reached: `aab` with a limit of 5 gives `baa`, the sorted letters.

### Cost

Counting reads the string once. Each round of writing adds at least one letter, and finding a break letter checks at most 25 counters. That number never grows, so the time is O(n) for n letters. Beyond the answer itself we keep 26 counters, which is O(1) space.

With a very large alphabet, checking every counter would be slow. A max-heap, which hands over the largest item quickly, would then hold the letters. With k different letters the time is O(n log k).
