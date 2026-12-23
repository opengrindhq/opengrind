## Check every substring

What's hard here: a long string can have over a billion substrings to count, so we can't afford to look at each one. Looking at each one is still the place to start.

Fix a start. Move the end one letter at a time, and keep a set of the letters seen so far. Each time the set holds all three, count one substring. Then do the same from the next start.

The picture below runs this on `babcbac`. The grid has a cell for every substring: its row is the start, its column the end. Each step fills one row.

<figure data-figure="every-substring"></figure>

No substring is skipped, so the count is right. But a string of `n` letters has about n²/2 of them. That is O(n²) time. For 50,000 letters it is about 1.25 billion checks, which is too slow. The set never holds more than three letters, so it is O(1) space.

Now look down a column of the grid instead of along a row. The green cells always sit together at the top.

## Count starts from the latest letter positions

A column is one end, `i`. The question becomes: how many starts work for this end?

The insight: a start works when the last `a`, the last `b` and the last `c` up to `i` are all inside the substring. So only the earliest of those three places matters. Start there or before it, and all three are inside. Start after it, and that letter is missing.

So keep one number for each letter, the last place we saw it, and -1 if we haven't. At each end:

1. Set the last place of the new letter to `i`.
2. Take `earliest`, the smallest of the three.
3. If it is -1, a letter hasn't turned up yet, so add nothing.
4. Otherwise the starts from 0 to `earliest` all work. Add `earliest + 1`.

In the picture below, each step settles a whole column. Watch the purple entry, the earliest of the three: the green cells reach down to exactly that row.

<figure data-figure="last-places"></figure>

The columns add 0, 0, 0, 2, 2, 4 and 5, which makes 13. When the `b` at place 4 arrives, the earliest place doesn't move. The same two starts work again, so the column adds 2 again.

This is a form of the sliding window technique: `earliest` is the latest start that works, and it only ever moves forward.

### Why nothing is missed

Every substring has one end, so it sits in exactly one column. In that column it is counted when its start is at or before `earliest`, which is exactly when it holds all three letters. So each good substring is counted once, and no other is counted.

### Two traps

- **Adding 1 for each end.** Many starts can work for one end. On `aabc`, both `aabc` and `abc` end at the `c`. Adding 1 returns 1, but the answer is 2.
- **Using the latest place, not the earliest.** On `cab` the latest place is 2, so that adds 3. But `ab` and `b` have no `c`. Only the whole string counts, so the answer is 1.

### Cost

Each letter changes one number, takes the smallest of three and does one sum. That is constant work, so the whole pass is O(n) time. We store three places and a total, so it is O(1) space.
