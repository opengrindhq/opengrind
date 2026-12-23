## Count the bouquets on every day in turn

The answer is a day, but nothing in the row points to it. A bush that blooms early is no use if its neighbours bloom late.

One case is settled first. `m` bouquets use `m × k` bushes, so a shorter row can never give them: return -1.

Any other row has an answer. By the last bloom day every bush is in bloom, and the row is long enough.

So pick one day and ask how many bouquets it gives. Counting the bushes in bloom isn't enough, because a bouquet needs neighbours. Read the row from the left and keep the length of the run: the bushes in bloom side by side.

- A bush in bloom makes the run one longer.
- A bush not in bloom ends the run, so it goes back to 0.
- When the run reaches `k`, that is a bouquet. Start again from 0, so no bush is used twice.

The picture below counts the bouquets for the fourth example, on day 3 and then on day 4. Watch what one bush not yet in bloom does to its neighbours.

<figure data-figure="one-day"></figure>

Now try the days in order from the first bloom, and stop at the first with enough bouquets. The picture below does this on the first example.

<figure data-figure="try-each"></figure>

This is correct, because every earlier day was tried first. But bloom days go up to a billion, and each try reads the whole row. That is O(n × D) time, where D is the largest bloom day, and O(1) space.

## Search over the day, testing each guess with one scan

Bushes stay in bloom. So a bouquet you can make on one day can still be made on every later day.

The picture below shows the same row on three days. Watch the green only grow.

<figure data-figure="only-more"></figure>

So the days split once, into too early and late enough, and we want the first late enough day. One try in the middle settles a whole side.

Keep two days, `low` and `high`, with the answer always between them. Start `low` at the first bloom day and `high` at the last. Then count the bouquets on the middle day, `mid`.

- If there are enough, every later day has enough too, so none of them is the earliest. Move `high` onto `mid`, which may be the answer.
- If there are too few, every earlier day has too few as well. Move `low` to `mid + 1`.

Stop when `low` and `high` meet. The picture below runs this on the first example. The crossed-out days never need another look.

<figure data-figure="halve-days"></figure>

Three tries find the day that took eight in order. Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A day is crossed out for one of two reasons. It is too early, or an earlier day also has enough. The answer is neither, so it is never crossed out. `mid` is always below `high`, so each try shrinks the range until one day is left.

### Two traps

Taking the `m × k` earliest bushes ignores where they stand. In `scattered-trap`, three bushes bloom on day 1, but no two are neighbours. That version returns 1, and the answer is 50.

Counting one bouquet for each run wastes long runs. In `long-run-trap`, six bushes in a row make two bouquets of three on day 1. Counted once, the answer comes out as 9.

### Cost

Each try reads the row once, and each try halves the range. A range of a billion days needs about 30 tries. That is O(n log D) time. Only a few numbers are kept, so space is O(1).

In C++ and Java, multiply `m × k` in 64 bits. It can pass what 32 bits hold, and then the -1 check goes wrong.
