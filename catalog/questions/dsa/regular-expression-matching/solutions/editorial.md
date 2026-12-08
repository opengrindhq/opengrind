## Try every choice

Match the two strings from the left. Most pattern pieces are simple: a letter or a dot must match the current text letter, and both move on by one. A star is the choice. It can match zero copies of the piece in front of it, which skips two pattern pieces, or it can match one more copy, which moves on by one text letter and keeps the same star.

Trying both choices at every star is correct. It can be very slow, though. The same pair of positions is reached again and again by different paths. With patterns like `a*a*a*a*` that can split a run of letters in many ways, the number of calls grows exponentially: O(2^(m+n)) time in the worst case, O(m+n) space for the recursion. On short strings it is fine, so it only falls behind on the hardest inputs at the limit.

## Fill a table from the end

Make a table `ok[i][j]` that says whether the rest of the text from `i` matches the rest of the pattern from `j`. The answer is `ok[0][0]`. Fill it from the bottom right, because each cell only looks at cells further along.

Take the text `orange` and the pattern `o.a*n`. The piece `a*` at column 2 looks at two cells: the one that skips the star, and the one a text letter further on that stays at the star. In the text, `o` matches `o`, the dot takes `r`, the star takes `a`, and `n` matches `n`. The pattern is now used up, but `ge` is left in the text, so the cell for the start is false and the answer is false.

There are `(m+1) * (n+1)` cells, and each one does constant work: O(m*n) time and O(m*n) space.
