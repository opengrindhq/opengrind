## Try every gap and every ball

One ball can empty a whole row, or do nothing at all. It depends on the gap. The picture below plays one turn: clearing one group closes the gap, and the balls that meet can make a new group.

<figure data-figure="one-turn"></figure>

So after every ball, clear the row again and again until nothing more goes.

Which gap is best? We can't tell by looking, so the simplest way is to try them all. The picture below puts one ball in each gap of the same row.

<figure data-figure="every-gap"></figure>

With more balls in hand, what is left after one turn is the same question again: a shorter hand and a new row. So a function can call itself on that row and hand. An empty row needs 0 more balls. An empty hand with balls still in the row is impossible. Otherwise the answer is 1 for this ball, plus the fewest for what is left, and we keep the smallest.

Different moves often leave the same row and hand. Keep the answer for each such pair, and read it when the pair comes back. Sort the hand first, so the same balls always look the same.

### Cost

This is correct, because no move is skipped. But a row of 16 balls has 17 gaps, and there are up to 5 colors to try. That is up to 85 choices on the first turn alone, and as many again under each of them.

Call the different row and hand pairs `s`, the colors `c`, and all the balls together `m`. Each pair tries up to `c · m` moves. One move reads the row again for each group it clears, which is O(m²) at worst. So the time is O(s · c · m³). The space is O(s · m), for the answers kept.

## Insert only beside its own color or inside a pair

Most gaps are a waste. A ball between two balls of other colors joins nothing. If those two also differ from each other, it holds nothing apart either. The picture below sorts the six gaps of the same row.

<figure data-figure="skip"></figure>

The gap inside a pair is the easy one to miss. Why put a ball where it matches nothing? The next picture plays the row `RRWWRRBBRR` with a `W` and a `B` in hand. First each ball joins its own color. Then the `B` goes inside a red pair.

<figure data-figure="split-pair"></figure>

The split keeps one red back. Six reds then go as three and three, not as four with two stuck.

Now the whole search, on the row `BBRB` with two `R` balls. Watch for the first ball that clears nothing but sets up the second. Watch too for the orange box: its row and hand came up before, so its answer is read. Keeping answers like this is called memoization.

<figure data-figure="search"></figure>

The search makes 11 moves here. Trying every gap makes 29.

### Why nothing is missed

A ball in a skipped gap changes nothing now. It can wait in the hand until it has a match to join or a pair to split. That is the reason to skip, not a full proof: a lone ball could still get in the way later. So we compared the two searches on every row of up to 11 balls in three colors, with every hand of up to 3. They always agreed.

Two rules look close but are wrong:

- **Insert only when three meet at once.** On `BBRB` with `RR`, no first ball does that, so this rule returns -1. The answer is 2.
- **Insert only beside the same color.** On the split example above it returns -1. The answer is 2.

### Cost

The bound is the same, O(s · c · m³) time and O(s · m) space. What shrinks is `s`, the number of row and hand pairs reached, because each turn has fewer gaps to try. The hand has at most 5 balls, so the search is never more than 5 turns deep.
