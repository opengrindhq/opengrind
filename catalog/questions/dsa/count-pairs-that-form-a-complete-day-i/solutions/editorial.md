## Check every pair

One entry can pair with many others, and the numbers alone don't show which. 18 pairs with 6, and it pairs with 30 too.

The simplest way is to add up every two entries and see whether the sum is a multiple of 24. Starting the second entry after the first keeps an entry from meeting itself. It also counts each pair once.

The picture below does this for `[30, 6, 18, 48, 24]`. The grid has one cell for every pair, and each step fills one. Watch the rows of 30 and 6 in the columns after both: they are whole, or not, in the same places.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. A list of 100 entries has 4,950 pairs, so it is fast enough here. But the time is O(n²), with O(1) space. At 100,000 entries it would be about 5 billion pairs, so an interviewer will ask for better.

## Count by leftover hours

Why do 30 and 6 behave alike? 30 hours is one whole day and 6 more. Adding a whole day never changes whether a sum is a whole number of days. So only the hours left over matter: what remains after dividing the entry by 24.

That leaves 24 kinds of entry, 0 to 23. And each kind can be completed by only one kind:

- An entry that leaves 6 needs one that leaves 18, because 6 + 18 fills a day.
- An entry that leaves 0 is already whole days, so it needs another that leaves 0.

So take the entries in order, and tally how many earlier ones left each number of hours. A new entry reads one tally, the one it needs. That number is how many pairs it makes with earlier entries. Then the entry goes into its own tally. Counting by leftover like this is called counting remainders, or counting modulo 24.

The picture below runs it on the same five entries. Watch the entry of 18 hours. Two earlier entries leave 6, so one look finds both pairs.

<figure data-figure="tally-leftovers"></figure>

### Why nothing is missed

Take any valid pair. When we reach its later entry, the earlier one is already in the tally that entry reads. So the pair is counted then, and only then. Anything else in that tally also completes the entry, so no wrong pair gets in.

### Two easy mistakes

The needed leftover is `24 - leftover`, except when the leftover is 0. Then that sum gives 24, and no entry leaves 24. On `[24, 48]` a version that looks for 24 returns 0, but the answer is 1. Taking `% 24` once more turns the 24 into 0.

The order matters too. If an entry joins its tally before it looks, one that leaves 0 or 12 finds itself. On `[12, 12]` that returns 3, but the answer is 1.

### Cost

Each entry costs one look and one update, so this is O(n) time. There are always 24 tallies, however long the list is, so it is O(1) space.
