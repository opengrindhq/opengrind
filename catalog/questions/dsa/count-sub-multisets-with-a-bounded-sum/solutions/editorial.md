## Add up the ways for every number of copies

Equal numbers look the same in a pick. With `nums = [2, 2]` there is one way to make 2, but two different 2s to take. Deciding on each number in turn would count that pick twice.

So decide once per distinct value: how many copies do we take? Two picks with the same counts are the same pick, so each pick is counted once.

Listing every pick is hopeless. The values 1 to 199 alone have 2^199 of them. But we only care about sums, and the sums here never pass 20,000. So keep one box for each sum, holding how many picks make it.

Start with no values: one way to make 0, the empty pick. Then let in one value at a time. To make the sum `s` with `k` copies of the value, the earlier values must make `s - k × value`. Add up those boxes for every `k` from 0 to the number of copies we have.

The picture below runs this on `nums = [2, 1, 1]` with the range 2 to 3. Watch the blue boxes: there is one for each number of copies that fits.

<figure data-figure="each-count"></figure>

Zeros are left out of the boxes, because they never change a sum. We can take none of them, or one, up to all. So multiply the final count by `zeros + 1`. With `nums = [0, 4, 4]` and the range 0 to 4, the 4s give 2 picks and the 0 doubles that to 4.

Let `n` be how many numbers there are and `S` their sum. Each value adds up to `count + 1` boxes for each sum, so the time is O(n × S). The boxes take O(S) space. With 20,000 ones, that is about 200 million additions, too slow in Python.

## Bounded knapsack with stride prefix sums

Look at two sums that are one value apart. Their blue boxes are nearly the same, yet we added them up from scratch both times.

Keep a running total instead. The total at `s` is the box above it plus the total one value back. That covers 0 copies, 1 copy, 2 copies, and so on with no limit. It allows too many copies, but they are easy to take off. More than `count` copies means starting at least `count + 1` values back. All of those boxes are already added up, in the running total at `s - (count + 1) × value`.

So one subtraction gives each box. The picture below runs the same example. Watch the orange total: it covers exactly the orange boxes, the ones that need a copy we don't have.

<figure data-figure="one-subtraction"></figure>

Choosing items under a limit on copies, with a box for each sum, is called a bounded knapsack. Totals kept over boxes a fixed distance apart are stride prefix sums.

### Why it's correct

Every pick uses some number of copies of the current value, from 0 to `count`. Each number matches one blue box. The subtraction leaves those boxes and no others, so nothing is missed or counted twice.

The distance is where it goes wrong. Going back only `count × value` takes off the box for using all the copies. `nums = [1, 1, 1]` with the range 2 to 2 still gives the right 1, so it hides the slip. On `nums = [7]` with the range 0 to 7, it returns 1, but the answer is 2.

Mind the modulo too. Both totals are already reduced, so the difference can be negative. In C++, Java and JavaScript, add `10^9 + 7` before reducing again.

### Cost

Call the number of distinct values `D`. Each one takes a pass over the sums, so the time is O(n + D × S). The sum is at most 20,000, so there are at most 199 distinct values above zero: 1 + 2 + … + 200 is already 20,100. That makes about 4 million steps. A few rows of boxes are kept at a time, so the space is O(S).
