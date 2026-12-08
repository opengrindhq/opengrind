## Opposite pairs and a zero

Any two numbers that are opposites, like 4 and -4, add up to 0. So build the list from pairs: for each k from 1 up to half of n, add k and -k. Every pair adds to zero, so the total is zero. Every pair uses a new positive number and its negative, so no value repeats.

If n is odd, one place is left over. Put a 0 there. Zero is different from every pair's values, and it adds nothing to the total.

On the first example, `n = 6`:

| Step | Pair added | List so far | Total so far |
|---|---|---|---|
| k = 1 | 1, -1 | 1, -1 | 0 |
| k = 2 | 2, -2 | 1, -1, 2, -2 | 0 |
| k = 3 | 3, -3 | 1, -1, 2, -2, 3, -3 | 0 |

There are three pairs, which makes six values, and no zero is needed because n is even.

The loop adds two numbers per step, so the time is O(n), and the list itself is the only extra storage.
