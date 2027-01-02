## Check every number in the range

One number is easy to test: add its digits, multiply its digits, and divide. The trouble is the range, which can hold almost a billion numbers.

Start with the direct way. Go from `l` to `r` and test each number. The picture below runs this on the range 40 to 45.

<figure data-figure="every-number"></figure>

It is correct, because no number is skipped. But it visits every one, and each test reads up to 9 digits. That is O((r − l + 1) · log(r)) time and O(1) space, which is too slow for a billion numbers.

## Walk the digits and count by digit sum and digit product

A range has two ends to watch. We can get rid of one of them.

<figure data-figure="take-off"></figure>

So we need one function: count the beautiful numbers from 1 up to a limit.

### What a start needs to remember

Build numbers from the left digit. Call the digits chosen so far a start. Which digits after it make a beautiful number?

Only two facts about the start matter, its digit sum and its digit product. A next digit `d` turns them into `sum + d` and `product × d`. The picture shows two starts that agree on both.

<figure data-figure="same-ending"></figure>

So we don't keep a list of starts. We group them by sum and product, and keep only how many are in each group. Giving a group a next digit moves all its starts at once.

### The limit's own digits

Most starts are already below the limit, so any digit may follow. One start is different: the limit's own first digits. After it, only a smaller digit drops below the limit. The same digit keeps matching, and a bigger one goes past it.

So we follow that one start by itself. The picture below counts up to 22. Watch 21 arrive: it joins the group that 12 is already in.

<figure data-figure="walk"></figure>

With more digits nothing changes: each place gives every group ten next digits. Counting with groups of starts like this, one digit at a time, is called digit DP.

### Zeros in front

A number shorter than the limit begins with zeros in this walk. They are not digits of the number. If they were multiplied in, its product would become 0, and 11 would look beautiful.

So while the sum is still 0, a zero leaves the start as it was, with sum 0 and product 1. At the end, the group with sum 0 is the number 0. It is not a positive integer, so we don't count it.

### Why nothing is missed

Every number up to the limit is one choice of digits, and it lands in one group or is the limit itself. Numbers in the same group have the same sum and product, so they are all beautiful or all not. Each beautiful number is counted once.

### Cost

Let `d` be the number of digits, at most 9, and `S` the most groups held at once. Each group tries 10 digits at each place, so the time is O(10 · d · S) and the space is O(S). For the limit 999,999,999 there are only 18,843 groups at the end, instead of a billion numbers.
