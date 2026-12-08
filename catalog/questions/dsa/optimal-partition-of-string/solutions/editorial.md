## Try every cut with a table

Let `best[i]` be the fewest pieces that cover the first `i` letters. The first piece starts at 0, so `best[0]` is 0. For each end `i`, try every start `j` before it. If the letters from `j` to `i - 1` are all different, that piece can follow the best cover of the first `j` letters, so `best[i]` can be `best[j] + 1`. The answer is `best[n]`.

This is correct. Checking each piece for repeats and trying every start costs O(n³) time, with O(n) space for the table.

## Cut when a letter repeats

Read the letters from the left and keep the letters of the current piece in a set. When the next letter is already in the set, the current piece must end before it. Start a new piece with that letter, so the set holds only that letter, and count one more piece.

Why cut only at the first repeat, and not sooner? Suppose some best answer ends a piece earlier than that. Move its end to the first repeat: the piece is still free of repeats, and the next piece now starts later, so it has fewer letters left to cover. Repeating this never raises the count. So every cut is forced, and no cut is wasted.

Walk through example 2, with `s = "dvdf"`:

| Letter | Set before | Action | Pieces |
|---|---|---|---|
| d | {} | add | 1 |
| v | {d} | add | 1 |
| d | {d, v} | repeat: cut, set is {d} | 2 |
| f | {d} | add | 2 |

The answer is 2.

The loop does constant work per letter, so the time is O(n). The set holds at most 26 letters, so the space is O(1).
