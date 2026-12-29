## Sort, then check every number

Any set of values can be deleted, so there seem to be far too many choices. But only the smallest value left matters.

Say we want to keep a certain value as the smallest. Then everything smaller must go, and nothing else has to. So sort `nums` and walk up from the smallest value. The number of values already passed is the number of deletions.

For each value, check the numbers in `nums_divide` one by one. Stop at the first number it doesn't divide. The first value that divides them all is the one to keep, because any later value needs more deletions.

The picture below does this on the fourth example. Watch the value 4: it divides 24 and 36, and only the third number, 30, rules it out.

<figure data-figure="every-check"></figure>

This is correct, but each value may need a check against every number. With 100,000 values and 100,000 numbers, that can reach 10 billion checks. The time is O(n log n + n × m), for `n` values and `m` numbers to divide. The sorted copy takes O(n) space.

## Greatest common divisor, then a sorted scan

Each value asks the same question: do I divide all of these numbers? One number can answer it for the whole list.

Take 24 and 36. A value that divides both also divides what is left when we take one from the other, 36 − 24 = 12. And 24 and 36 are both made of whole 12s, so a value that divides 12 divides both. So "divides 24 and 36" and "divides 12" mean the same thing.

12 is the largest number that divides both, their greatest common divisor, or GCD. One subtraction isn't always enough. In general, keep taking the smaller number from the larger until the two are equal, and that number is the GCD. The code does the same faster, with remainders.

Combine it with the next number in the same way, and one number ends up standing for the whole list. The picture below reads the list, keeping track of every number that still divides everything read. Watch the largest one, in green.

<figure data-figure="shared"></figure>

For 24, 36 and 30 it ends at 6. Now run the same walk, with one check for each value.

<figure data-figure="one-check"></figure>

The first walk made ten checks, and this one makes four. Both keep 6 and delete three values. The 9 stays, although it divides neither 24 nor 30, because it is never the smallest.

### When nothing works

If the walk runs out of values, none of them divides the GCD. At least one value must stay, so the answer is -1.

<figure data-figure="none-fits"></figure>

### Why it's correct

A value divides every number exactly when it divides their GCD, so the single check never gives a wrong verdict. The values are tried in increasing order. So the first one that passes has the fewest values below it, and those are exactly the ones to delete. Equal values are each counted, since leaving one copy behind would leave it as the smallest.

The GCD has to cover the whole list. Checking against the first number alone breaks on `nums = [2, 3]` and `nums_divide = [4, 9]`. There, 2 divides 4, so that code returns 0. But neither value divides both numbers, and the answer is -1.

### Cost

Finding a GCD of two numbers takes O(log V) steps, where V is the largest value. We do that for each of the `m` numbers, then sort `n` values and scan them once. The time is O(m log V + n log n). The sorted copy takes O(n) space.
