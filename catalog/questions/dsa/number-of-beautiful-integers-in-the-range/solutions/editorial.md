## Check every number in the range

The rule is easy to test on one number. The trouble is the range, which can hold a billion of them.

Start with the direct way. Go from `low` to `high` and skip every number that `k` doesn't divide. For the rest, count the even digits and the odd digits. If they are equal, add one to the count.

The picture below runs this on the range 2 to 40 with `k` = 7. Each step is one multiple of 7.

<figure data-figure="every-number"></figure>

It is correct, because no number is skipped without a test. But it visits every number, and each test reads up to 10 digits. That is O((high − low + 1) · log(high)) time and O(1) space, which is too slow for a billion numbers.

## Count up to each limit with a memo table

A range has two ends to watch. We can get rid of one of them.

<figure data-figure="take-off"></figure>

So we need one function: count the beautiful numbers from 1 up to a limit.

### What a start needs to remember

Build a number from its first digit. Call the digits chosen so far a start. Which later digits turn it into a beautiful number?

Only two facts about the start matter:

- **Its remainder:** what it leaves when divided by `k`. Adding a digit `d` changes it to `(rem * 10 + d) % k`.
- **Its gap:** even digits minus odd digits. Each new digit moves it up or down by one.

At the end, both must be 0. So two starts with the same remainder and the same gap are finished by exactly the same digits. The picture shows this for the starts 1 and 7, with `k` = 3.

<figure data-figure="same-ending"></figure>

That is what saves the work. Count the ways to finish a start once, and store the count under its remainder and gap. This is called memoization.

### The walk

The picture below counts up to 81. Watch start 7: its whole column is skipped, because start 1 already gave the answer.

<figure data-figure="walk"></figure>

Start 8 shows why the limit needs care. It has the same remainder and gap as start 2, but it is also the first digit of 81. We can't go on to 87. The code calls such a start `tight`: it still matches the limit, so its next digit is capped. A tight start never reads or stores a count.

Longer numbers work the same way. Each start tries its next digit and asks the same question again, one place further on. So the stored count also depends on the place. Choosing digits from the left and storing counts like this is called digit DP.

### Zeros in front

A number with fewer digits than the limit begins with zeros in this walk. They are not digits of the number, so they must not change the gap. The flag `begun` turns true at the first non-zero digit. It is part of what we store under, because an empty start also has remainder 0 and gap 0. The picture shows what happens when padded zeros are counted, on the range 3 to 11.

<figure data-figure="padded"></figure>

### Why nothing is missed

Every number up to the limit is one path of digit choices, and no two paths give the same number. We skip a path only when its count is already stored. So each beautiful number is counted once.

### Cost

Let `d` be the number of digits in `high`, at most 10. There are `d` places, `k` remainders and about `2d` gaps, and each start tries 10 digits. That is O(d² · k) time and the same space: a few thousand stored counts instead of a billion numbers.
