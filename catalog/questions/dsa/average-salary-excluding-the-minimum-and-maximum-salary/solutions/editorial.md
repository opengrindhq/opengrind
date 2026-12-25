## Sort, then drop the first and last

An average is a sum divided by a count. The count is easy here: two people are left out, so `n - 2` salaries are left. The sum is the hard part. The lowest and the highest salary can sit anywhere in the list, and we have to know which two they are.

The direct way is to sort a copy. The lowest salary is then first and the highest is last. Drop one from each end and average the salaries left.

The picture below runs it on the first example, `salary = [5000, 1200, 8800, 3000, 2600]`.

<figure data-figure="sorted"></figure>

Sorting `n` salaries takes O(n log n) time, and the sorted copy takes O(n) space. For 100 salaries that is quick enough. But look at what we paid for. Sorting put every salary in its place, and we needed only two of them.

## Track the total, the lowest and the highest in one pass

Order never changes a sum. So add up everyone, and take the lowest and the highest out of the total at the end. Three numbers are enough for that, and one pass finds all three.

The picture below runs it on the same list. Watch the salaries turn green. A green one has a lower salary and a higher salary somewhere in the list, so it always counts.

<figure data-figure="one-pass"></figure>

### Why it's correct

After each salary, `lowest` and `highest` are right for everything read so far. A new salary can only beat one of them or fall between them. So after the last one, they are right for the whole list.

The total holds each salary once. All salaries are different, so exactly one is the lowest and exactly one is the highest. Taking those two out leaves the sum of the other `n - 2`.

### Where it goes wrong

It is tempting to drop the first and the last box without sorting. The picture below tries that on the first example. The test `unsorted-ends` catches it too.

<figure data-figure="front-and-back"></figure>

Three smaller slips are caught by the tests too:

- **Whole-number division.** `remainder-trap` has the average 2166.67. In C++ and Java, dividing two integers gives 2166, so turn one of them into a decimal first.
- **Stopping one short.** In `last-is-lowest` the lowest salary comes last. Compare every salary, the last one included.
- **Starting `lowest` at 0.** No salary is below 0, so 0 would stay the lowest. `example-1` catches it. Start both at the first salary.

### Cost

Each salary is read once, with one addition and two comparisons, so the time is O(n). We keep only a few numbers however long the list is, so the space is O(1).
