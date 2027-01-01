## Check every number

One number is easy to test: write it out and count the copies of the digit. The trouble is the range, which can hold a billion numbers.

Start with the direct way. Go from `low` to `high`, count the copies in each number, and keep the numbers with exactly `times` of them. The picture below looks for one 0 in the numbers 97 to 103.

<figure data-figure="every-number"></figure>

It is correct, because every number is tested. But each test reads up to 10 digits, and it happens for every number in the range. That is O((high − low + 1) · digits) time and O(1) space. For a billion numbers, this is too slow.

## Count up to each limit, digit by digit

A range has two ends to watch. We can get rid of one of them.

<figure data-figure="take-off"></figure>

So we need one function: count the matching numbers from 1 up to a limit.

### What a start needs to remember

Build a number from its first digit. Call the digits chosen so far a start. Which later digits finish it?

The picture shows three starts when we want exactly one 3. Watch which last digits turn green.

<figure data-figure="same-ending"></figure>

Starts 1 and 2 are finished by the same digits, because both hold the same number of 3s. So count the ways to finish once, and store the count under the place and the number of copies used. This is called memoization.

### The walk

The picture below runs the first example, from 20 to 35. Watch start 2: its whole row is skipped, because start 1 already gave the answer.

<figure data-figure="walk"></figure>

Start 3 shows why the limit needs care. It is also the first digit of 35, so we can't go on to 36. The code calls such a start `tight`: its digits are still the same as the limit's, so its next digit is capped. Without the cap, this example returns 0. `tight` is part of what we store under, so a capped count is never used for a start that is free.

Longer numbers work the same way. Each start tries its next digit and asks the same question one place further on. A start with more than `times` copies is dropped at once. Choosing digits from the left and storing counts like this is called digit DP.

### Zeros in front

A number with fewer digits than the limit begins with zeros in this walk. They are not digits of the number, so they must not count as copies of 0. The flag `begun` turns true at the first non-zero digit. Until then, a 0 adds nothing. The picture shows what happens when padded zeros are counted.

<figure data-figure="padded"></figure>

`begun` is part of what we store under too. After `0` or after `1`, no zero has been used. But a 0 chosen next counts only after the `1`.

### Why nothing is missed

Every number up to the limit is one path of digit choices, and no two paths give the same number. We skip a path only when its count is already stored, or when it holds too many copies. So each matching number is counted once.

### Cost

Let `D` be the number of digits in `high`, at most 10. There are `D` places and `times + 1` possible numbers of copies, and the two flags only multiply that by four. Each start tries at most 10 digits. That is O(D · (times + 1) · 10) time and O(D · (times + 1)) space. Even for a billion numbers, it stores fewer than a hundred counts for each limit.
