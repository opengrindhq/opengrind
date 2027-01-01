## Try every split

There are two choices to make: which digits go in each number, and in what order. Neither answer is obvious at first.

The order is the easy part. A group of digits makes its smallest number when the smallest digit comes first. So put all the digits in increasing order, and let each number keep its digits in that order.

Now only the groups are left. Try every way to share the digits out, add the two numbers, and keep the smallest sum. Swapping the two numbers changes nothing, so the largest digit can always go to the second one.

The picture below tries `num = 9876`. Watch how the sum changes when one number has three digits.

<figure data-figure="every-split"></figure>

It is correct, because no split is skipped. Each digit except the largest has two choices. So `d` digits give about 2^(d − 1) splits, and building each one takes `d` steps. That is O(2^d × d) time and O(d) space.

With at most 10 digits there are 511 splits, so this is fast enough. But each extra digit doubles the work, and the code never says why 68 + 79 wins.

## Deal the sorted digits alternately

A digit adds more in some places than in others. In a hundreds place it counts a hundred times, and in a units place only once. So look at the places first.

**Keep the lengths even.** Say one number has at least two digits more than the other. Move its front digit to the front of the shorter number. It now counts at most a tenth as much, and no other digit changes. So the lengths never need to differ by more than one.

**Give the small digits the big places.** Five digits split three and two. The places then count 100, 10, 10, 1 and 1. The smallest digit takes the 100, the next two take the tens, and the last two take the units.

The picture below runs this on `num = 50342`. Each row of the big grid is a place, and each column is a digit. Watch the tinted cells: each step takes the cheapest cell in the top open row.

<figure data-figure="deal"></figure>

Going down the places like this, the digits join the first number, then the second, then the first again. So the code is short: sort the digits, then deal them out in turn, like cards to two players. Taking the best choice at each step and never going back is called a greedy method.

### Why nothing beats it

Take any other arrangement with even lengths. Somewhere a larger digit sits in a bigger place than a smaller digit. Trade the two. The larger digit now counts less, and the smaller one gains less than that, so the sum falls. Keep trading, and you reach the arrangement we built.

Digits that are equal, or places that count the same, can swap freely. So 34 + 25 is also 59.

### Zeros need no special case

Zeros come first in the order, so they take the biggest places and add nothing there. For `num = 2020` the numbers are 02 and 02, and the sum is 4.

### The tempting mistake

After sorting, it is easy to cut the line of digits in half instead of dealing them out. The picture below tries that on `num = 9876`.

<figure data-figure="halves"></figure>

It gives 67 + 89 = 156. Dealing gives 68 + 79 = 147.

### Cost

Sorting `d` digits takes O(d log d) time, and dealing them out takes one pass. The digits and the two numbers take O(d) space. Here `d` is at most 10.
