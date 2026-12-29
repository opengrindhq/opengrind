## Walk from every cell in every direction

The grid hides far more numbers than it has cells. The same digits read the other way make a new number, and a long walk makes a number at every cell it reaches. The hard part is to take every walk, and each one only once.

So first ask how many there are. A walk is fixed by its starting cell and its direction. The largest grid has 36 cells and 8 directions, so there are 288 walks of at most 6 cells each. That is at most 1,728 numbers, and none has more than 6 digits. We can afford to make every one.

### One line of digits

A walk doesn't build each number from scratch. Adding a digit on the right means multiplying by 10 and adding the digit: 11 and then a 2 gives 11 × 10 + 2 = 112.

The picture below runs the code on the last example, a single column. Watch 11 appear twice, and watch what happens after 21.

<figure data-figure="both-ways"></figure>

Three things decide the count:

- **Every number on the way counts,** not only the one at the end of the walk. The first walk makes 11 before it makes 112.
- **The same two cells are read from both ends.** Those are two walks, so 11 counts twice.
- **A walk goes on after a number that isn't prime.** 21 fails, but the next cell makes 211, which is prime.

A single digit is never above 10. So the code starts each walk with the first digit already read, and tests from the second cell on.

To test a number, look for its smallest divisor from 2 up, and stop at the square root. If a number has a divisor above its square root, it has a matching one below. A number with none is prime.

### The whole grid

Now do the same from every cell of a full grid, in all eight directions. Keep a count for each prime in a hash map, where the key is the prime and the value is how many times it was made. The picture below walks the first example and stops at each prime.

<figure data-figure="tally"></figure>

At the end, 61 and 67 have both been made twice. The rule picks the larger, so the answer is 67.

### Why it is correct

Every number in the question comes from one start, one direction and one length. The loops visit each of those once, so no number is missed and none is counted twice by mistake.

The tie is the easy place to slip. Taking the first prime with the highest count returns 61 on the first example. Compare the count first, then the prime itself.

If no prime was made, the map is empty. Then return -1, as on the second example, where the walks make only 54 and 45 above 10.

### Cost

There are `m × n` starts, and a walk is never longer than the longer side of the grid. That makes O(m × n × (m + n)) numbers, and the same bound on time. Each prime test tries fewer than 1,000 divisors, because a number of 6 digits has a square root below 1,000. We treat that as a constant.

The map holds at most one entry for each number made, so the space is O(m × n × (m + n)) too.
