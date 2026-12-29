## Play the rounds as written

Each round needs the smallest and the largest value left. In the list as given, they could be anywhere.

So look for them. Scan the row, remember the smallest and the largest value not yet taken, and take both out. Then record their average. After `n / 2` rounds the list is empty.

We want to count different averages, so we record them in a set, a collection that keeps each value once. Adding an average that is already there changes nothing.

The picture below plays the first example. Watch the last row: the second round gives the same average as the first, so it doesn't grow.

<figure data-figure="rounds"></figure>

There are `n / 2` rounds and each scans all `n` values. That is O(n²) time, and O(n) space for the marks and the averages. With at most 100 values this passes. The waste is plain, though: each scan starts over and forgets what the last one saw.

## Sort, then pair the ends

Taking out two values never changes the order of the others. So put the values in order once, and the order holds for every round.

In a sorted row the smallest value is at the left end and the largest at the right end. Take both away and what remains is a shorter sorted row. Its smallest and largest are again at its ends. So round after round, the pairs are first with last, second with second-last, and so on inward.

There is one more thing to save. An average is half of a pair's sum. Two averages are equal exactly when the two sums are equal. So count different sums and never divide.

The picture below runs this on the same example. The values left are always one block in the middle, and each round reads only its two ends.

<figure data-figure="ends"></figure>

The sums are 10, 10 and 8. That is two different sums, so the answer is 2, the same as before.

### Why it is correct

Each pair is exactly the pair the rules take out in that round. When values tie, it doesn't matter which copy goes, because the numbers recorded are the same.

Two near-misses fail:

- **Pairing without sorting.** On `nums = [0, 10, 1, 9]`, first with last and second with third gives sums 9 and 11, so it returns 2. The rounds really take 0 with 10 and then 1 with 9, so the answer is 1.
- **Halving with whole-number division.** On `nums = [0, 3, 0, 2]` the averages are 1.5 and 1. Whole-number division turns both into 1 and returns 1, but the answer is 2. Counting sums avoids this, because 3 and 2 stay different.

### Cost

Sorting takes O(n log n) time. The pass over the pairs is O(n), so sorting decides the total. The sorted copy and the set of sums take O(n) space.
