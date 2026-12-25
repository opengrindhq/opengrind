## Check every group

Any tile can start a group, and the groups overlap. Some of them also wrap past the last tile and carry on at the first.

The simplest way is to check them all. Take each starting tile in turn. Compare the neighbours inside its group, pair by pair. If no pair matches, the group counts. In code, tile `i` past the end is `i % n`, so a group wraps by itself.

The picture below does this for the first example, where `k` is 4. Watch the crosses: they are the same two matches, met again and again.

<figure data-figure="every-group"></figure>

It is correct, because no group is skipped. But a group of `k` tiles has `k - 1` pairs, and each group starts reading from scratch. Take a ring of 100,000 tiles that alternates all the way round, with groups of 50,000. That is about 5 billion comparisons. The time is O(n·k) and the space is O(1).

## Walk round the ring once

Two groups that start side by side share almost all their pairs. Only one pair is new. So we want to compare each new pair once and remember what the earlier pairs told us.

One number is enough. Call it the run: how many tiles in a row, up to this one, alternate. If the new tile differs from the one before, the run grows by 1. If it matches, the run starts again at 1, because no group with both tiles can count.

**A group alternates exactly when the run at its last tile is at least `k`.** So at each tile we ask one question, and never look back.

The groups that wrap need care. Their last tile comes after the seam, where the last tile meets the first. So the walk goes on past the seam for `k - 1` more tiles.

The picture below walks the first example. Watch the run drop to 1 at a match, and the columns marked "again" finish the group that wraps.

<figure data-figure="one-walk"></figure>

Moving a group-sized window along a list is called a sliding window. Here the run replaces the window: we never store it or read it again.

### Why nothing is missed

Every group has one last tile, and the walk reaches all `n` of them, from step `k - 1` to the last step, counting steps from 0. A run of at least `k` there means every pair in the group differs. A shorter run means a match sits inside the group.

The test is "at least `k`", not "exactly `k`". The picture below shows why, on a ring with no match at all.

<figure data-figure="no-break"></figure>

A ring of one colour is the opposite case. Every tile matches the one before, so the run stays at 1. Since `k` is at least 3, the answer is 0.

### The traps

**Reading the tiles as a line.** Groups that wrap are then never tried. The picture below makes this slip on `[1, 0, 1, 1, 0]` with groups of 3. It finds 1 group, but there are 3.

<figure data-figure="never-wraps"></figure>

**Stopping one pair short.** A group of `k` tiles has `k - 1` pairs. On `[0, 1, 1, 0]` with groups of 3, checking only the first pair counts 2 groups, but the answer is 0.

<figure data-figure="one-short"></figure>

### Cost

The walk visits `n + k - 1` tiles and makes one comparison at each. That is O(n + k) time. Since `k` is at most `n`, it is less than two trips round the ring. Only a few numbers are kept, so the space is O(1).
