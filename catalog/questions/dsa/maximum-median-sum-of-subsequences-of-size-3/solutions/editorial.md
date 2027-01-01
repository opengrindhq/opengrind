## Build one group at a time

Every group of three loses two numbers: one above its median and one below it. The hard part is choosing which numbers to lose.

Look at the largest number of all. Nothing else sits above it, so the best median you can get is the second-largest. The largest is the partner that makes that possible. If the two largest tie, either one is the median, and the sum is the same.

The group needs a third number below the median. It is lost whatever it is, so lose the smallest.

That settles one group. Scan for these three numbers, remove them, and do the same with the numbers left. The picture below runs this on example 4. Watch the bottom row: only small numbers are lost below.

<figure data-figure="groups"></figure>

It is correct, for a reason the next approach makes plain. But it is slow. Each of the `n / 3` rounds scans all the numbers left, several times over. With 99,999 numbers, that is billions of looks. That is O(n²) time, and O(n) space for the copy of the list.

## Sort and take every second value from the top

The slow part is finding the same three places again and again. Put the numbers in order once, and nothing needs a scan. The two largest left are always next to each other at the top, and the smallest left is at the bottom.

So the medians sit at positions `n - 2`, `n - 4`, `n - 6` and so on. There are `n / 3` groups, so stop after `n / 3` of them.

The picture below runs it on the same example. It makes the same three groups. Watch the brace: it grows by one pair at each step, and half of what it covers is green.

<figure data-figure="from-the-top"></figure>

Making the best choice at each step, and never undoing it, is called a **greedy** algorithm.

### Why it's correct

Every median has a number at least as large in its own group, and groups share no numbers. So of the 2 largest numbers, at most 1 can be a median. Of the 4 largest, at most 2 can be, and so on.

That means the best median is at most the 2nd largest number. The second-best is at most the 4th largest, and the third-best at most the 6th. Taking every second number gives you exactly those, so no split can do better.

### The traps

**Cutting the sorted numbers into threes.** It feels natural to group neighbours and add each middle one. But then the later groups lose large numbers below their medians, when small ones would do. The picture below shows it on the same numbers.

<figure data-figure="near-miss"></figure>

It ends with 22, while 27 is possible.

**Not stopping.** Taking every second number all the way down counts some that must be lost. On `nums = [2, 1, 3, 5, 4, 6]` that adds 5, 3 and 1 for 9. There are only two groups, and the answer is 8.

**A 32-bit total.** With 33,333 medians of up to 10^9, the total can pass 33 trillion. Use a 64-bit integer in C++ and Java.

### Cost

Sorting takes O(n log n) time, and the pass after it takes O(n). So the total is O(n log n) time. The sorted copy takes O(n) space.
