## Tally each value

One number in the list is easy to see twice. The missing number is harder, because it isn't there to be seen. You only find it by checking every number that should be there.

The simplest way is to take each number from 1 to n and scan the whole list for it. Finding it twice gives the repeated number, and not finding it gives the missing one. But that is n scans of n numbers. A list of 10,000 numbers takes 100 million looks, which is O(n²) time.

Most of those looks are wasted. Each scan passes over every number, but only cares about one. Instead, read the list once and let each number report itself.

**The numbers run from 1 to n, so each one can have its own counter in an array.** Number 3 adds one to `seen[3]`. Its value is the position, so there is nothing to search for.

The picture below runs this on the first example, `nums = [3, 1, 3, 4]`. Watch which counts end at something other than 1.

<figure data-figure="fill"></figure>

Now each count has one of three meanings. A 1 is a number that is in the list once, as it should be. A 2 is the repeated number, and a 0 is the missing one. A second loop reads the counts and keeps those two.

<figure data-figure="read"></figure>

An array of counts like this, with the value as its index, is called a counting array.

### Why it's correct

The list has n numbers and there are n counts, so the counts add up to n. The error left one number with a count of 2. Every other number that is present has a count of 1. That leaves exactly one number with a count of 0.

The second loop reads every count from 1 to n, so it can't miss either of them.

### Two traps

**Stopping at n − 1.** The largest number can be the one that is wrong too. On `nums = [1, 3, 2, 1]` the missing number is 4. A loop that stops at 3 never reads its count. The array needs `n + 1` slots for the same reason: arrays start at 0, so a number n needs a slot n. Slot 0 is never used.

**Sorting and taking the first gap.** In a correct sorted list, position 0 holds 1, position 1 holds 2, and so on. It is tempting to call the first position that breaks this the missing number. But a repeated number pushes the later ones along. In `nums = [1, 1, 2, 3, 4]` the first break is where 2 should be, and 2 is in the list. The missing number is 5.

### Cost

The first loop reads n numbers, and the second reads n counts. Each step is constant work, so this is O(n) time. The array of counts takes O(n) space.
