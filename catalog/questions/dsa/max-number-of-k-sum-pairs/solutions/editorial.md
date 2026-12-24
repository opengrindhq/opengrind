## Search for a partner again and again

Every number needs one exact partner to reach `k`, but we don't know whether it is in the list, or where.

The simplest way copies what the question says. Take the first number and add it to each number after it. If a sum is `k`, remove both and start over. If not, try the next number. Stop when no number left has a partner.

The picture below runs this on the last example, with `k = 10`. Watch the row of searches: 8 looks for a partner three times and fails each time.

<figure data-figure="search-again"></figure>

It is correct, because removing any pair is safe. Only a 7 can complete a 3, so it doesn't matter which 3 or which 7 goes.

But finding one pair can mean testing almost every pair of numbers, about n² of them. Up to n/2 pairs come out, and each time we start over. That is O(n³) time, and O(n) space for the working copy. We need to remember what has been ruled out.

## Sort, then close in from both ends

Sort the list, and one sum can rule out a number for good.

Add the smallest number to the largest. There are three cases:

- **The sum is `k`.** Count one operation and step past both.
- **The sum is too small.** The smallest number fell short even with the largest one, so it has no partner. Step past it.
- **The sum is too big.** The largest number went over even with the smallest one. Step past it.

Repeat until fewer than two numbers are left between the ends. Moving two ends toward each other like this is called two pointers.

The picture below runs it on the same list. The grid has a cell for every pair, and each sum settles a whole row, a whole column, or both.

<figure data-figure="close-in"></figure>

Five sums settled all 28 pairs. A number is dropped only when nothing left can complete it, or when it has just been used. So no operation is lost.

Sorting takes O(n log n) time. The walk after it takes at most `n - 1` sums. The sorted copy takes O(n) space.

## Count each value, then pair the counts

Look at which numbers ever meet. With `k = 10`, every 3 goes with a 7, and every 7 with a 3. Where they stand in the list never matters. Only how many there are does.

So count the copies of each value. A table that finds a value's count in one lookup is called a hash map. Two copies of 3 and one copy of 7 make one pair, because the 7s run out first. In general, a value and its partner make as many pairs as the smaller of their two counts.

Two cases need care:

- **A value and its partner both get a turn.** Count their pairs only at the smaller value, or each pair is counted twice.
- **A value can be its own partner.** Each pair of 5s takes two copies, so three 5s make one pair. Halve the count and round down.

The picture below gives each value one turn. Watch the two colours: they mark the only copies that can meet.

<figure data-figure="partner-counts"></figure>

### Why nothing is missed

Every pair adds a value to its partner, so it belongs to exactly one turn. Turns never compete for the same number, so making the most pairs in each gives the most overall.

It is tempting to keep only a set of the values still waiting for a partner. On `nums = [1, 1, 1, 5, 5]` with `k = 6`, the set holds a single 1. The first 5 uses it, and the second 5 finds nothing. That returns 1, but the answer is 2.

### Cost

Counting takes one pass, and each different value then gets one turn with one lookup. A lookup takes constant time on average, so this is O(n) time. The table can hold every number when all are different, so it is O(n) space.
