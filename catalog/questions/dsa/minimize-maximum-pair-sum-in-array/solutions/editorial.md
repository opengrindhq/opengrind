## Sort, then pair the smallest with the largest

One bad pair decides the cost of the whole split. So we can't judge a pair by itself: a cheap pair now may leave two large numbers for each other later.

The simplest way is to try every split and keep the cheapest. Six numbers split into pairs in 15 ways, ten numbers in 945, and twenty in more than 650 million. With 100,000 numbers that is hopeless.

### Start with the largest number

Look at the largest number. It must go with someone, and the smallest number adds the least to it. But would another number need that small partner more?

No. Take any split where the largest number sits with someone else. Let its partner and the smallest number trade places. The picture below does this with 9 and 1, taken from two pairs of a split.

<figure data-figure="swap"></figure>

Before the swap, the worse of the two scores is 9 + 5. Afterwards, both scores are below it.

So the largest number can always take the smallest. Set those two aside, and the numbers left are the same problem again.

### Pair from both ends

Finding the largest and smallest again and again would be slow. Sort the numbers once, and they are always the two outer ones still left. Moving in from both ends like this is called **two pointers**.

The picture below runs this on example 4. Watch the row of largest scores: the second pair sets the answer, not the first.

<figure data-figure="ends"></figure>

### Why it's correct

Call the largest number `L` and its partner `x`. The smallest number is `s`, and it sits with `y`. After the swap the pairs are `L + s` and `y + x`.

`s` is no bigger than `x`, and `y` is no bigger than `L`. So neither new score is above the old `L + x`, and the cost never rises. This is an **exchange argument**: any best split can be turned into ours, one swap at a time, without getting worse.

### The traps

**Pairing neighbours.** Sorting makes it tempting to pair each number with the one beside it. The picture below shows what that saves up for the end.

<figure data-figure="neighbours"></figure>

The two largest numbers always meet, which is the highest score any pair can have.

**Skipping the sort.** The two ends of the input are not its smallest and largest numbers. On `nums = [5, 1, 2, 3]`, pairing the ends as given costs 8. The answer is 6.

**Returning the first score.** The largest number doesn't always make the largest score. On `nums = [3, 8, 8, 4, 1, 2]` the first pair scores 1 + 8 = 9. The second scores 2 + 8 = 10, and that is the answer.

### Cost

Sorting takes O(n log n) time. The pass after it makes `n / 2` pairs, which is O(n), so the total is O(n log n). The sorted copy takes O(n) space.
