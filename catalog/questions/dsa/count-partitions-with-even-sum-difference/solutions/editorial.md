## Measure every cut

Each cut gives its own left sum and right sum, so it looks as if each one needs its own work.

Adding up both parts again for every cut is wasteful. When the cut moves one place, only one number changes sides. So add up the whole list once, and keep a running left sum. The right sum is then `total - left`.

The picture below does this on the first example. Watch the last column of the grid, and by how much it changes.

<figure data-figure="every-cut"></figure>

This is correct, because every cut is tested exactly as the statement says. Each cut takes constant work, so the time is O(n). The space is O(1).

Every difference came out even, and that is no accident. When 3 crossed over, the left sum gained 3 and the right sum lost 3. The difference grew by 6, and an even change can't turn an even number odd.

## Check the total once

Is there a way to know the answer without looking at any cut?

The total adds every number. The difference adds the left numbers and takes the right ones away. So to get from the total to the difference, subtract the right sum twice:

`difference = total - right - right`

Two equal amounts always make an even number. Taking an even number away never turns even into odd, or odd into even. The picture below shows it for each cut of the first example.

<figure data-figure="flip-signs"></figure>

So with an even total, every cut counts. The next picture runs the second example, where the total is odd.

<figure data-figure="odd-total"></figure>

With an odd total, no cut counts. Whether a number is even or odd is called its parity, and here the total's parity decides every cut.

That leaves almost no code. Add up the list. If the total is even, return the number of cuts, which is `n - 1`. Otherwise return 0.

<figure data-figure="add-once"></figure>

### Mistakes to avoid

- **Testing the left sum alone.** On `[2, 1, 1, 2]` the middle cut has an odd left sum of 3. But 3 − 3 is 0, which is even. Testing only the left sum returns 2, and the answer is 3.
- **Counting `n` cuts.** A cut after the last number leaves the right part empty. On `[7, 7]` there is one cut, not two.
- **Testing for odd with `% 2 == 1`.** This matters if you measure the cuts. On `[2, 3]` the difference is −1. In C++, Java and JavaScript, `-1 % 2` is `-1`, so the test misses it. Compare with 0 instead.

### Cost

Adding up the list takes O(n) time, and the answer follows in one step. Only the total is stored, so the space is O(1). The first approach has the same time and space. This one is shorter, and it shows why the answer is always 0 or `n - 1`.
