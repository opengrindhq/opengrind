## Sort the values and scan

Put every cell into one list and sort it. In a sorted list, a repeated value shows up as two equal neighbours. A missing value shows up as a jump of more than one between neighbours, and the walk can notice the first number that doesn't match the count so far. Sorting dominates the cost: O(n² log n) time, O(n²) space.

## Count how often each value appears

Make an array of counts indexed by value, with room for the values 1 to n squared. Add one for each cell. Then one value has count two (the repeat) and one value has count zero (the missing one). This takes O(n²) time and O(n²) space. It's easy to check, but the array holds far more than the two answers need.

## Compare totals of values and of squares

Let `a` be the repeated value and `b` the missing one. Compare two totals with the clean totals for 1 to `N`, where `N = n * n`:

- The sum of the cells minus the sum of 1 to N is `a - b`.
- The sum of the squares of the cells minus the sum of the squares of 1 to N is `a² - b²`, which equals `(a - b) × (a + b)`.

Divide the second difference by the first to get `a + b`. Then `a = (a - b + a + b) / 2` and `b = a - (a - b)`.

Take `[[4, 2], [1, 4]]`, so `N = 4`. The sum of the cells is 11 and the clean sum is 10, so `a - b = 1`. The squares sum to 37 and the clean squares sum to 30, so `a² - b² = 7`. Then `a + b = 7`, which gives `a = 4` and `b = 3`.

The walk over the cells is O(n²) time with O(1) extra space. Large totals need 64-bit integers: the squares total for the largest grid is over five billion.
