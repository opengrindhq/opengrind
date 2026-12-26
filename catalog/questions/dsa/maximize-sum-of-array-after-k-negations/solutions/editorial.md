## Repeatedly find and negate minimum

Flipping a negative number raises the sum. But all `k` flips must be used, even after the last negative is gone.

What does one flip do? Flipping `x` replaces it with `-x`, so the sum changes by `-2x`. Flipping -8 adds 16. Flipping 3 costs 6. So the smallest number is always the best one to flip: it gains the most, or costs the least.

The simplest way does just that. Scan the whole list, flip the smallest number, and repeat `k` times.

The picture below runs this on `nums = [-8, 3, -5, 6, 9]` with `k = 5`. Each step is one flip, and fills one row of the grid: a cell for every number looked at. Watch which number the last three scans find.

<figure data-figure="scan-each-flip"></figure>

The answer, 25, is right. But the last three scans all found the same number. It went down, up and down again.

Each flip looks at all `n` numbers, so this is O(k × n) time. With 10,000 flips and 10,000 numbers, that is 100 million looks. Working on a copy of the list takes O(n) space.

## Sort and flip negatives greedily

The scans repeat two kinds of work, and we can skip both.

**While negatives remain,** the flips go to them from smallest to largest. A number we flip up is no longer negative, so the order of the others never changes. Sorting once gives that order.

**When no negative remains,** the spare flips mostly cancel. Two flips of the same number leave it as it was. So an even number of spare flips costs nothing. An odd number leaves one flip that must be spent, and the smallest number loses the least.

The picture below shows the same example, sorted, with one chip for each flip. Watch the three chips left after the negatives are done.

<figure data-figure="pair-off"></figure>

Choosing the best flip first, and never going back on it, is called a greedy approach.

### Why it's correct

Suppose there are more negatives than flips. Each flip can turn up one negative at most, and we turn up the ones that gain the most. That is why the sort matters. On `nums = [-2, 4, -9, -5, 1]` with `k = 2`, flipping negatives in the order given returns 11. The answer is 17.

Otherwise every negative gets turned up, so the sum is as large as it can be. If the spare flips are even in number, we keep that sum. If they are odd, no choice of flips can leave every number at zero or above, unless one of them is zero. At least one number must end up negative, and the smallest one loses the least. A zero loses nothing.

### The trap

The smallest number has to be found again after the flips. In the example, the sorted list started with -8, which is now 8. Flipping that first number again would cost 16 instead of 6. On `nums = [-10, 2]` with `k = 2`, this mistake returns -8, but the answer is 8.

### Cost

Sorting takes O(n log n) time. Turning up the negatives, finding the smallest number and adding up take O(n). The size of `k` no longer matters, because spare flips are never carried out. The sorted copy takes O(n) space.
