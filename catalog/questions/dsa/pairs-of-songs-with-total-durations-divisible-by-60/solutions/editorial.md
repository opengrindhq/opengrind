## Check every pair

One song can pair with many others, and the lengths alone don't show which. 40 pairs with 20, and so does 100.

The simplest way is to add up every two songs and see whether the sum is a multiple of 60. Starting the second song after the first keeps a song from meeting itself, and counts each pair once.

The picture below does this for `[40, 100, 60, 20, 120]`. The grid has one cell for every pair, and each step fills one. Watch the rows of 40 and 100: they are whole, or not, in the same columns.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 60,000 songs make about 1.8 billion pairs. That is O(n²) time and O(1) space, which is too slow.

## Tally each leftover

Why do 40 and 100 behave alike? 100 seconds is one whole minute and 40 more. Adding a whole minute never changes whether a sum is a whole number of minutes. So only the seconds left over matter: what remains after dividing the length by 60.

That leaves 60 kinds of song, 0 to 59. And each kind can be completed by only one kind:

- A song that leaves 20 needs one that leaves 40, because 20 + 40 fills a minute.
- A song that leaves 0 is already whole minutes, so it needs another that leaves 0.

So take the songs in order, and keep a tally of how many earlier songs left each number of seconds. A new song reads one tally, the one it needs. That number is how many pairs it makes with earlier songs. Then the song goes into its own tally. Counting by leftover like this is called counting remainders, or counting modulo 60.

The picture below runs it on the same five songs. Watch the song of 20 seconds. Two earlier songs leave 40, so one look finds both pairs.

<figure data-figure="tally-leftovers"></figure>

### Why nothing is missed

Take any valid pair. When we reach its later song, the earlier one is already in the tally that song reads. So the pair is counted then, and only then. Anything else in that tally also completes the song, so no wrong pair gets in.

### Two easy mistakes

The needed leftover is `60 - leftover`, except when the leftover is 0. Then that sum gives 60, and no song leaves 60. On `[60, 120, 180, 1]` a version with a spare tally for 60 returns 0, but the answer is 3. Taking `% 60` once more turns the 60 into 0.

The order matters too. If a song joins its tally before it looks, one that leaves 0 or 30 finds itself. On six songs of 30 seconds that returns 21, but the answer is 15.

### Cost

Each song costs one look and one update, so this is O(n) time. There are always 60 tallies, however many songs there are, so it is O(1) space.
