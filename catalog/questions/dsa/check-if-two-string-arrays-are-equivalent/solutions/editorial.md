## Join both lists and compare

Join the pieces of `word1` into one string, join the pieces of `word2` into another, and compare the two. Where the cuts fall does not matter once the pieces are joined. This is correct and short. It takes O(L) time, where L is the total length of both lists, and O(L) space, because two full strings are held in memory.

## Walk both lists together

The joined strings are never needed. Keep two positions: which piece each list is on, and which letter inside that piece. Compare the letters under both positions. If they differ, the answer is false. If they match, move both positions forward by one letter. When a piece runs out, move to the next piece in its list.

The two lists can cut the text in different places, so the pieces are not compared as units. Each letter is compared once, so the time is O(L). Only four counters are kept, so the space is O(1).

Walk through `word1 = ["pen", "ci"]` and `word2 = ["p", "enci"]`:

| Step | Letter from `word1` | Letter from `word2` | Result |
|---|---|---|---|
| 1 | `p` (piece 0, letter 0) | `p` (piece 0, letter 0) | match; `word2` moves to its next piece |
| 2 | `e` (piece 0, letter 1) | `e` (piece 1, letter 0) | match |
| 3 | `n` (piece 0, letter 2) | `n` (piece 1, letter 1) | match; `word1` moves to its next piece |
| 4 | `c` (piece 1, letter 0) | `c` (piece 1, letter 2) | match |
| 5 | `i` (piece 1, letter 1) | `i` (piece 1, letter 3) | match; both lists are used up |

Both lists are used up at the same time, so the answer is true.
