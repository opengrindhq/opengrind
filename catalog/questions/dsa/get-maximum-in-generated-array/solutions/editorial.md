## Work out each value on its own

To find the value at index `k`, follow the rules back. An even index copies the value at half its index. An odd index adds the values at `(k - 1) / 2` and `(k + 1) / 2`. Each step halves the index, so the chain of calls is only about log₂ k deep.

An odd index makes two calls, though, and each of those can branch again. One value can take up to about `k` steps to work out. Doing that for every index from 0 to `n` is O(n²) time in the worst case, and O(log n) space for the recursion. At 100 that is a few thousand steps, so this is fine for the limits.

## Fill the list in order

Each value depends only on smaller indexes. So fill the list from index 2 up to `n`, in order. Each entry is one lookup and one addition. Keep the largest value seen so far, and return it at the end.

This is O(n) time and O(n) space.

Take `n = 9`. Index 2 copies index 1, so it is 1. Index 3 adds indexes 1 and 2: 2. Index 4 copies index 2: 1. Index 5 adds indexes 2 and 3: 3. Index 6 copies index 3: 2. Index 7 adds indexes 3 and 4: 3. Index 8 copies index 4: 1. Index 9 adds indexes 4 and 5: 1 + 3 = 4. The largest value is 4.
