## Check every number

Testing one number is easy: compare its first digit with its last. The trouble is the range, which can hold 10^15 numbers.

Start with the direct way. Go from `low` to `high`, write each number as text, and compare the two end characters. Count the ones that match.

The picture below runs this on the range 3512 to 3523.

<figure data-figure="every-number"></figure>

It is correct, because no number is skipped. But the work grows with the size of the range. That is O((high − low + 1) · log(high)) time, since writing a number takes one step for each digit. Only one number's text is kept at a time, so the space is O(log(high)).

Notice how regular the matches are. Here they are ten apart. We should be able to count them without visiting them.

## Count by length and first digit

Two ends make the range awkward, so deal with one at a time. Count the matching numbers from 1 up to `high`. Then take away those from 1 up to `low - 1`. What is left lies from `low` to `high`. So we need one function that counts up to a limit.

That function goes by length and first digit. The picture below fills one row for each length, on the range 20 to 40. Watch which cells differ between the two grids at the end.

<figure data-figure="by-length"></figure>

### Longer numbers have a middle

Pick a length and a first digit. The last digit must be the same, so it is fixed too. Only the middle digits are open.

A number with fewer digits than the limit always fits. Three digits starting with 3 look like 3_3, and the middle can be any of 10 digits. So that cell holds 10.

At the limit's own length, we have to be careful. Take the limit 3523. Starts 1 and 2 are below 3, so all 100 middles fit for each. Starts 4 to 9 are too big. That leaves start 3.

Compare those numbers with the limit from the left. At each middle place, a smaller digit puts the number under the limit, and the middle places after it are free. An equal digit means we must look at the next place.

<figure data-figure="one-start"></figure>

The last group is the one people get wrong. Once the middle digits equal the limit's, only one number is left. It fits only when its last digit is not above the limit's last digit.

So the four rows for 3523 add up to 9 + 9 + 90 + 253 = 361. The same count for 3511 is 359. The range 3512 to 3523 therefore holds 2 matching numbers, as the scan found.

### Why nothing is missed

Every matching number has one length and one first digit, so it belongs to exactly one cell. Inside a cell, each number either equals the limit or first differs from it at exactly one place. So each number is in exactly one group, and none is counted twice.

The second count must stop at `low - 1`. If it ran up to `low`, it would take away `low` itself. On the range 11 to 11 that gives 0, but the answer is 1.

### Cost

Let `d` be the number of digits in `high`, at most 16. There are `d` lengths and 9 first digits. Each walk visits up to `d` places, and builds a power of ten with up to `d` multiplications. That is O(d³), or O(log³(high)): a few thousand steps at most, however wide the range is. The limit's digits are kept as text, so the space is O(log(high)).

Counting numbers under a limit by walking its digits is the idea behind digit DP. Here no table is needed, because the middle digits have no rule to remember.
