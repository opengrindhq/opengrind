## Try every face for every die

Roll the first die and try each of its faces. For each face, count the ways the remaining dice can make the rest of the target. Add these up.

This is correct, but the work grows with k to the power n. At 30 dice with 30 faces there are far more rolls than any computer can visit, so it is hopeless for the largest inputs. It is still worth saying out loud, since it is the direct reading of the statement.

## A table of ways

Count the ways for each number of dice and each total. Let the entry for `d` dice and total `s` be the number of ways to roll `d` dice and get `s`. The last die shows some face `f` from 1 to `k`, and the other dice must have made `s - f`. So the entry adds up the entries for the row before, for each face that fits.

With one die, the entry is 1 for every total from 1 to `k`, and 0 otherwise. Build one row per die. The answer is the entry for `n` dice and the target. This takes O(n × target × k) time.

## Window sum over the previous row

The faces that can lead to total `s` are the totals from `s - k` up to `s - 1` in the row before. As `s` goes up by one, that window slides by one. So each entry is a window sum, and a running prefix sum over the previous row gives every window in constant time.

Take the modulo at each step, and when subtracting two prefix sums, add the modulus back before the final modulo so the result stays positive.

On the first example, `n = 2`, `k = 4`, `target = 5`: the first row is 1 for totals 1 to 4. For the second row, total 5 needs the previous totals 1 to 4, which sum to 4. The answer is 4.

This takes O(n × target) time and O(target) space.
