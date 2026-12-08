## Compare every pair of positions

Take each position in turn, and compare its number with the number at every later position. Each time the two numbers match, that is one good pair. Checking all the pairs is correct and easy to follow.

There are n times (n - 1) divided by 2 pairs to check. With at most 100 numbers, that is 4,950 at most, so this approach is quick at these limits. It takes O(n^2) time and O(1) space.

## Count the numbers already seen

Go through the list once, and keep a count of how many times each number has appeared so far. When a number arrives, every earlier copy of it forms a pair with this position. So add the current count for that number to the total, and then raise the count by one.

Walk through the first example, `nums = [4, 2, 4, 4, 9]`:

- The first 4 finds no earlier 4. The total stays at 0, and the count for 4 becomes 1.
- The 2 finds no earlier 2. The total stays at 0.
- The second 4 finds one earlier 4, so the total becomes 1. The count for 4 becomes 2.
- The third 4 finds two earlier 4s, so the total becomes 3. The count for 4 becomes 3.
- The 9 finds no earlier 9. The total stays at 3.

The answer is 3. This takes O(n) time and O(n) space for the counts.

Both approaches give the same answer. The counting version is the one to write, because it reads each position once and would still be fast if the limits grew.
