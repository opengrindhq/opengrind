## Check every pair

Each number plays two roles. Against later numbers, its first digit matters. Against earlier numbers, its last digit matters. So order decides which digit we read.

The simplest way is to check every pair. Take the first digit of the earlier number and the last digit of the later one. Find the largest factor they share, called the greatest common divisor, or GCD. If it is 1, the pair counts.

The picture below does this on `nums = [23, 27, 36, 19, 38]`. Each cell is one pair, and each step writes the GCD of its two digits. Watch the first two rows once they are filled.

<figure data-figure="every-pair"></figure>

Five cells are green, so the answer is 5.

This is correct, because no pair is skipped. With `n` numbers there are about `n² / 2` pairs, and each GCD of two digits takes a few steps at most. That is O(n²) time and O(1) space. At 100 numbers it is only 4,950 pairs, so it passes here. A longer list would make it slow.

But it repeats work. The rows for 23 and 27 agree wherever both have a cell, because both numbers start with 2. We ask the same question once for 23 and again for 27.

## Walk left to right with a running count of leading digits

To a later number, 23 and 27 are the same thing: an earlier number that starts with 2. There are only nine possible first digits. So we don't need the earlier numbers at all, only how many of them start with each digit.

Keep nine tallies, one for each first digit. For each number, going left to right:

1. Take its last digit.
2. For each first digit from 1 to 9, check whether the two digits share no factor other than 1. If so, add that digit's tally to the total.
3. Add this number to the tally of its own first digit.

The picture below runs this on the same list. The middle line of the grid says which first digits work with the current last digit. Watch 19: one yes above the tally for 2 counts both 23 and 27.

<figure data-figure="tally-digits"></figure>

This array of tallies is a frequency array, and we use it as a running count: it always describes the numbers already passed.

### Why nothing is missed

Every pair has one later number. When we reach that number, the earlier one is already in exactly one tally. So the pair is judged once, by the right two digits, and never again.

The order of steps 2 and 3 matters. If a number joins its tally first, it can pair with itself. On `nums = [11, 11]` that mistake returns 3, but there is only one pair.

Comparing the whole numbers fails too. 12 and 24 share the factor 12, yet the digits 1 and 4 share only 1. That pair counts.

### Cost

Each number does nine checks on single digits, however long the list is. That is O(n) time. The tallies always take the same small space, so it is O(1) space.
