## Keep the latest match

The value `x` may appear many times, or not at all. We want the last place it appears, but when we meet a match we can't tell whether another one follows.

Reading from the front, the safe plan is to save the position of each match and read on. A new match always has a higher position than the saved one, so it replaces it. Whatever is saved after the last number is the answer.

The saved position starts at -1. If nothing matches, it is never replaced, and -1 is what we return.

The picture below looks for 8 in the fourth example, where 8 appears twice. The lower row holds the answers still possible. Watch the orange box: it marks the latest match, and it isn't final until the last number is read.

<figure data-figure="latest-match"></figure>

This is correct, and it takes O(n) time and O(1) space. But it always reads all `n` numbers. Here the answer was found at position 2, and we still had to read three more numbers to be sure of it.

## Scan from the end

The only doubt about a match was the numbers after it. So read those first: start at the last position and move back.

Now the first match we meet has nothing but misses after it. It is the last match in the list, and we can stop.

The picture below runs this on the same list. Each miss rules out one answer, its own position. The match settles all the rest at once.

<figure data-figure="from-the-end"></figure>

The 8 at position 0 is never read. Going through a list in order like this is called a linear scan, here run backwards.

### When x isn't there

One miss is not enough to return -1, because `x` may still be further back. The picture below looks for 9 in the second example. Watch how long -1 has to wait.

<figure data-figure="no-match"></figure>

So `return -1` goes after the loop, never inside it.

### Why it's correct

When we return a position, it holds `x`, and every position after it was read and missed. So it is the last match. When we return -1, every position was read and none held `x`.

Two near-misses break this:

- Reading from the front and stopping at the first match returns the wrong end. On `arr = [4, 2, 4, 9]` with `x = 4`, it gives 0, but the answer is 2.
- Ending the loop before position 0 skips a number. On `arr = [6, 1, 2, 3, 5]` with `x = 6`, it gives -1, but the answer is 0. The loop condition must be `i >= 0`, not `i > 0`.

### Cost

In the worst case `x` is at position 0 or missing, and we read all `n` numbers. So this is still O(n) time, the same as the first approach. The gain is that we stop early whenever `x` appears later in the list. We store only the current position, so it is O(1) space.

No method can do better in the worst case. If we left a number unread, it could be the only match.
