## Try every arrangement

Four digits can make many pairs of numbers, and it isn't clear at first which pair is cheapest. But four digits are few enough to try everything.

They have 24 orders. Each order can be cut after the first, second or third digit. The part before the cut is one number, and the rest is the other. That makes 72 sums, and we keep the smallest.

The picture below runs this on the first example, `num = 5214`. It stops only where a smaller sum turns up. At the end, look at what the green cells have in common.

<figure data-figure="every-order"></figure>

It is correct, because every way to build the two numbers is one order and one cut. The number of digits never changes, so 72 sums is a fixed amount of work: O(1) time and O(1) space.

It is fast enough. But it doesn't tell us why 39 wins.

## Sort the digits and place them

The same four digits are used in every sum. Only their places change what they add. A tens digit counts ten times, and a units digit counts once.

Could one number have three digits? Its front digit would count a hundred times. Move that digit in front of the other number, which has only one digit, and it counts ten times instead. Nothing else changes, so the sum never gets worse. Two numbers of two digits are enough.

So exactly two digits must take the tens places. **The tens places cost the most, so give them the two smallest digits.** The other two take the units places.

Watch the grid in the picture below. It holds the total for every pair of digits that could take the tens places. One choice rules out all the others.

<figure data-figure="tens-first"></figure>

Which number each digit joins doesn't matter: 14 + 25 and 15 + 24 are both 39. So the code adds the two tens digits, multiplies by ten, and adds the two units digits.

Making the cheapest choice for each place, and never going back, is called a greedy method.

### Why nothing beats it

Take any other choice of tens digits. Then some tens digit is larger than some units digit, or equal to it. Trade the two. The tens digit counts ten times and the units digit once, so the sum drops by nine times their difference. If they are equal, it stays the same. Keep trading, and the two smallest digits end up in the tens places.

### Zeros need no special case

Zeros sort to the front, so they fill the tens places first. A zero there adds nothing, and the number simply has one digit. Any zero left over adds nothing either. The picture below runs the second example, `num = 3010`.

<figure data-figure="zeros-in-front"></figure>

### The tempting mistake

After sorting, it is easy to cut the line of digits in half: the first two make one number, the last two the other. The picture below tries that on `num = 6312`.

<figure data-figure="neighbours"></figure>

It gives 12 + 36 = 48. The smallest sum is 13 + 26 = 39.

### Cost

Sorting four digits and adding them is a fixed amount of work. That is O(1) time and O(1) space.
