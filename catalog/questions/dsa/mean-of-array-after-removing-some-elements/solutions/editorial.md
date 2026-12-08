## Sort, then average the middle

The smallest and largest values are the ones to remove, and they are only at the ends once the values are in order. So sort a copy of the array first. Leave the input alone.

Next, work out how many values to drop at each end. That is 5% of the length, and because the length is a multiple of 20 it is always a whole number: `cut = n / 20`. Skip `cut` values at the start and `cut` values at the end, add up what is left, and divide by the number left, which is `n - 2 * cut`. Dividing by the full length would count the removed values in the mean, so it is wrong.

Sorting costs O(n log n) time and the copy takes O(n) space. With at most 1000 values, a simpler method that removes the ends one at a time would also be fast enough, but sorting is the clean way to see the answer.

On the first example, `arr = [50, 10, 40, 20, 30, 60, 70, 80, 90, 100, 15, 25, 35, 45, 55, 65, 75, 85, 95, 5]`:

- Sorted: 5, 10, 15, ..., 95, 100 (twenty values).
- `cut = 20 / 20 = 1`, so drop the 5 at the start and the 100 at the end.
- The kept values run from 10 to 95, 18 values in all, with a sum of 945.
- The mean is 945 / 18 = 52.5.
