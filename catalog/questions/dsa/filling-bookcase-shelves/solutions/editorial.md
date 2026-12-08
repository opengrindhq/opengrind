## Dynamic programming over final shelf ranges

Because books must appear in their exact given sequence, any valid shelf must hold a contiguous slice of books. This sequential structure naturally suggests dynamic programming.

Let `dp[i]` represent the minimum total bookcase height needed to place the first `i` books (`books[0]` through `books[i - 1]`). To compute `dp[i]`, we decide which books share the final shelf with book `i - 1`:

1. Start with book `i - 1` on the final shelf.
2. Iterate backwards through index `j` from `i - 1` down to 0, adding each `books[j]` onto this shelf.
3. Keep a running sum of thickness `width` and running maximum height `max_h`.
4. As long as `width <= shelf_width`, this shelf is valid. The candidate total height is `dp[j] + max_h`, where `dp[j]` is the optimal arrangement for all preceding books.
5. Take the minimum over all valid `j`.

### Walkthrough

Consider `books = [[2, 4], [2, 3], [3, 5], [1, 2]]` and `shelf_width = 4`:

- **`dp[0] = 0`** (base case, no books).
- **`dp[1]` (book 0: `[2, 4]`):** Only book 0 fits: `dp[0] + 4 = 4`.
- **`dp[2]` (books 0–1):**
  - Book 1 alone on shelf 2: `dp[1] + 3 = 4 + 3 = 7`.
  - Books 0 and 1 together (thickness `2 + 2 = 4 <= 4`, height `max(4, 3) = 4`): `dp[0] + 4 = 4`.
  - Best is `min(7, 4) = 4`.
- **`dp[3]` (books 0–2):** Book 2 has thickness 3.
  - Book 2 alone: `dp[2] + 5 = 4 + 5 = 9`.
  - Books 1 and 2 together: thickness `2 + 3 = 5 > 4` (exceeds width).
  - Best is `9`.
- **`dp[4]` (books 0–3):** Book 3 has thickness 1, height 2.
  - Book 3 alone: `dp[3] + 2 = 9 + 2 = 11`.
  - Books 2 and 3 together: thickness `3 + 1 = 4 <= 4`, height `max(5, 2) = 5`: `dp[2] + 5 = 4 + 5 = 9`.
  - Best is `min(11, 9) = 9`.

The final answer is `dp[4] = 9`.

### Complexity

- **Time:** `O(n^2)` worst case, where `n` is the number of books. For each of the `n` states, we scan backwards at most `n` books.
- **Space:** `O(n)` to store the `dp` array.
