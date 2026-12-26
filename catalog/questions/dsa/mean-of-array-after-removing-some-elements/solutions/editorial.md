## Sort, then take the mean of the middle

The values to remove are the smallest and the largest, but they can be anywhere in the list.

### Remove them one round at a time

Read the whole list to find its smallest and largest value, and remove both. Repeat until enough values have gone.

This is correct, but every round reads the list again. A list of 1,000 values needs 50 rounds, so that is close to 50,000 reads. In general it takes O(n²) time, because both the rounds and the reads grow with the length.

### Why not the ends of the given list?

To avoid the rounds, it is tempting to remove values from the two ends of the list as it was given. The picture below tries that on the first example. It has 20 values, so one smallest and one largest value must go. Watch the 100.

<figure data-figure="by-position"></figure>

The list was in no order, so its ends told us nothing. The 100 was not at an end, so it stayed in and pulled the mean up.

### Sort once

A sorted list has its smallest values at the front and its largest at the back. So one sort finds everything that must go, and no round has to search again.

How many go depends only on the length. 5% is one in every 20, so the count for each end is `cut = n / 20`. The length is always a multiple of 20, so this is a whole number.

The picture below runs this on the same list. Watch the 100 move to the end of the sorted copy.

<figure data-figure="ordered-ends"></figure>

The count is one here, but it grows with the list. The next picture has 40 values, so two go from each end.

<figure data-figure="two-each-end"></figure>

### Why it's correct

After the sort, no value in the first `cut` places is larger than any value after them. So those places hold the smallest 5%. In the same way, the last `cut` places hold the largest 5%.

Equal values cause no trouble. If a removed value has a copy that is kept, it doesn't matter which copy went: the total is the same.

Three slips give a wrong mean:

- **Removing one value from each end, whatever the length.** On `two-each-end-trap`, a 0 and a 100 stay in. The mean comes out as 460 / 38, about 12.1, and the right answer is 10.
- **Dividing by the full length.** The removed values are not in the total, so they must not be in the count either. On `all-equal-twenty`, every value is 7, but this gives 126 / 20 = 6.3.
- **Removing every copy of the smallest and largest value.** On the third example, that removes all the 3s and all the 8s, and nothing is left.

Watch the language too. In C++ and Java, dividing two integers throws the fraction away, so turn the total into a `double` first. In JavaScript, a plain `sort()` compares numbers as text and puts 10 before 2, so give it a compare function.

### Cost

The sort takes O(n log n) time. Adding up the kept values is one pass, O(n), so the sort decides the total. The sorted copy takes O(n) space and leaves the list we were given unchanged.

With at most 1,000 values, the rounds would also be fast enough. The sort saves work on longer lists, and it is shorter to write.
