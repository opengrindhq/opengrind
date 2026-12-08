## Try every run

Any run of at least `k` entries is a candidate. Build running totals once, so the sum of any run is one subtraction. For each start, try every end at least `k` entries after it, work out the average, and keep the largest.

There are about n squared over two runs, so this is O(n^2) time and O(n) space. At the top limit of 10^4 entries that is about 5 * 10^7 steps. It is correct, and it passes every test here, but it grows fast with the length, and the next idea does not.

## Binary search on the answer

Guess an average `m`. Subtract `m` from every entry. A run whose average is at least `m` has a sum of zero or more after that shift. So the question "is there a run of at least `k` entries averaging at least `m`?" becomes "is there a run of at least `k` entries whose shifted sum is zero or more?"

That question has a quick check. Walk along the shifted running totals. At each position, the run ends here and must start at least `k` entries back. Keep the smallest running total seen up to that point, and see whether the current total is at least that small one.

If the check passes for `m`, the true answer is at least `m`, so move the guess up. If it fails, move it down. Sixty halvings of the range are more than enough for the error limit.

Take example 1, `nums = [2, 4, -1, 6]` and `k = 2`. With guess 3.5 the shifted entries are -1.5, 0.5, -4.5 and 2.5. No run of two or more has a sum of zero or more, so the answer is below 3.5. With guess 2.5 the run 4, -1, 6 passes, so the answer is at least 2.5. The search narrows in on 3, which is correct.

This is O(n log V) time, where V is the value range, and O(n) space.
