## Try every triple

Pick three indices `i < j < k` and check whether their values add up to the target. Count the triples that do, then take the count modulo 10^9 + 7.

With 3,000 values there are about 4.5 billion triples, so this is O(n³) time and O(1) space. It is correct, but far too slow at the limit.

## Count each value and combine the counts

Values only run from 0 to 100, so count how many times each value appears. Then loop over value triples `a <= b <= c` that add up to the target. For each one, count the index triples it gives:

- All three values differ: multiply the three counts.
- Two values are equal, `a = b < c`: choose 2 of the `a` positions and multiply by the count of `c`.
- Two values are equal, `a < b = c`: multiply the count of `a` by the number of ways to choose 2 of the `b` positions.
- All three are equal: choose 3 of the positions.

Only about 101 × 101 value pairs are visited, however long the array is. The time is O(n) and the space is O(1). Reduce the total modulo 10^9 + 7 at the end.

Walk through example 2, `arr = [4, 0, 4, 0, 4]` with target 4. The counts are 0 → 2 and 4 → 3. The only value triple with `a <= b <= c` that adds up to 4 is `(0, 0, 4)`. Two zeros are a choice of 2 from 2 positions, which is 1 way, and one 4 from three positions gives 3 ways. The answer is 1 × 3 = 3.
