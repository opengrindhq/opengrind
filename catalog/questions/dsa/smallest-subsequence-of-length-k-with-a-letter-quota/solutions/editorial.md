## Pick each place in turn

We want the smallest letter first. But the smallest letter may stand too late: too few letters may follow it to reach length `k`, or too few copies of `letter` to meet the quota.

So fill the answer one place at a time. For each place, find the last position we can afford:

- Enough letters must follow it to fill the other places.
- It, or something after it, must supply every copy still owed.

Take the smallest letter up to there, and the leftmost one on a tie. One more rule: when every place left is owed to the quota, only `letter` itself may be taken.

The picture below fills four places, with two b's required. The brace shows where each pick may come from.

<figure data-figure="places"></figure>

This is correct, because an earlier place always counts more than all the later ones. But every place reads its range again, which is O(n·k) time. With 50,000 equal letters and `k` of 25,000, that is over 600 million comparisons. The list of copies takes O(n) space.

## Keep the smallest characters in order

Let's read each letter once, and fix earlier picks as we go.

Say the last letter we kept is c, and we read a. A string with a in that place beats every string with c there, whatever follows. **So a bigger letter should go when a smaller one arrives, as long as the length and the quota can still be met.**

Two counts decide if it can go:

- **Length.** The letters kept under it, plus the letters still to read, must reach `k`.
- **Quota.** If it is a copy of `letter`, the other copies kept, plus the copies still to read, must reach `repetition`.

The copies still to read come from a list, `later`, filled once from right to left before we start.

When no more letters can go, the new one asks to join. A copy of `letter` joins if a place is free. Any other letter must also leave enough places for the copies still owed.

Watch the a arrive in the picture below. It drops c and one b, but the first b must stay. Then d is passed over, because the last place is saved for a b.

<figure data-figure="one-read"></figure>

We add and drop only at the end, so the kept letters are a stack. Its top gives way to smaller letters, so this is called a monotonic stack. Here the two counts can force it to hold a bigger letter below a smaller one.

### Why it is correct

**Dropping a letter.** Everything under it stays, and its place gets a smaller letter. The counts say a valid string can still be finished. So every string that keeps the old letter there loses.

**Keeping a bigger letter.** Without it, the length or the quota can't be met. It has to stay, and so does everything under it.

**Passing a letter over.** Either all `k` places are taken, or the free ones are all owed to `letter`.

The usual slip is to count the length and forget the quota. The picture below runs that on `cbab`, with `k = 2` and two b's required.

<figure data-figure="no-quota"></figure>

Two more slips are easy to make:

- **Not saving places.** On `abcabc` with `k = 3` and two c's required, a and b take the first two places. Only one place is left for two c's, and `abc` comes back. The answer is `acc`.
- **Never dropping a copy of the quota letter.** On `bdbcaeb` with `k = 4` and two b's required, that returns `bbab`. The second b can go, because another one comes later. The answer is `baeb`.

### Cost

One letter may drop many others, but each letter joins at most once and is dropped at most once. So the read is O(n) time, and so is filling `later`. That list has `n + 1` entries, so the space is O(n).
