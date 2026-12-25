## Try dropping either end

When the two ends of the string differ, one of them must go. But we can't tell which one.

So look at the first and last letter.

- If they match, keep both. That costs nothing, and the piece between them is left to check.
- If they differ, no palindrome keeps both. Spend one removal on the first letter. If that fails, come back and spend it on the last.
- If they differ and no removals are left, this way fails.

The picture below runs this on `abacc` with `k = 2`. Each box shows a piece and the removals left. Watch for the piece that comes up twice.

<figure data-figure="either-end"></figure>

This is correct, because it tries both choices whenever there is a choice. But each removal can double the number of pieces to check. That gives up to 2^k ways to spend the budget.

Along one way there are up to `n` pieces, and copying each takes up to `n` steps. So the time is O(2^k · n²). The waiting calls hold up to `n` pieces of up to `n` letters, so the space is O(n²). A random string of 1,000 letters with a budget of 300 never finishes.

## Keep the longest palindrome

Turn the question around. Every letter is either kept or removed, so the fewest removals leave the most letters. If the longest palindrome we can keep has `kept` letters, we must remove `n - kept`. The answer is whether that is at most `k`.

This helps because the budget is gone from the search. A piece now has one answer, the most letters it can keep, however we reached it. So work each piece out once and write it in a table. The cell in row `i` and column `j` is for the piece from position `i` to position `j`.

- A piece of one letter keeps 1. An empty piece keeps 0.
- If the ends match, take the cell one down and one left, for the piece between them. Add 2.
- If the ends differ, take the larger of two cells. The one below leaves out the first letter. The one to the left leaves out the last.

Fill the bottom row first, and each row from left to right. Then every cell we read is ready. The picture below does this for `abacc`. Watch the blue cells, which are the ones each step reads.

<figure data-figure="kept"></figure>

The top right cell is the whole string. It keeps 3 of 5 letters, as `aba`, so 2 must go, and the budget is 2.

The palindrome can skip letters, so it is a palindromic subsequence, not a run of neighbours. Filling a table for every piece of a string is called interval dynamic programming.

### Why each cell is right

When the ends match, keeping both never loses. Take a longest palindrome in the piece. If it uses neither end, both can be added around it. If it uses only one, make the other end that letter's partner, in place of the old one. The result is no shorter.

When the ends differ, at least one is not used. The two smaller pieces cover both cases.

### The traps

Always removing the left letter on a mismatch can waste the budget. On `aab` with `k = 1` it removes both a's, and returns false. Removing the `b` needs one removal, so the answer is true.

Counting the mismatched pairs is not enough either. In `abc` only one pair differs, but removing one letter leaves two that still differ. It needs 2 removals.

### The cost

There are about n²/2 pieces, and each cell reads at most three others. So the time is O(n²). A row reads only itself and the row below. The code keeps those two and throws the rest away, so the space is O(n).
