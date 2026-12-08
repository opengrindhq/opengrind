## Match the k-th piece by scanning

Pieces never pass each other, so the first piece in `start` must become the first piece in `target`, the second must become the second, and so on. This version lists the pieces of `start` in order. For each one, it scans `target` from the front to find the piece with the same number, then checks the letter and the direction. At the end it checks that `target` has no extra pieces.

Each scan can read the whole string, so the work is O(n²) time in the worst case, with O(n) space for the list of positions.

## Walk both strings together

Keep one pointer in `start` and one in `target`. Skip blanks in both. When both pointers stop on a piece, they must match, and the move must go the allowed way: an `L` can't end right of where it started, and an `R` can't end left of it. Then step both pointers on. When one string runs out, the other must have run out too.

Each character is read once: O(n) time and O(1) space.

Walkthrough on `start = "_L_R_"` and `target = "L___R"`. The first pieces are the `L` at 1 and the `L` at 0. The `L` moves from 1 to 0, which is allowed. The next pieces are the `R` at 3 and the `R` at 4. The `R` moves from 3 to 4, which is allowed. Both strings have no pieces left, so the answer is `true`.
