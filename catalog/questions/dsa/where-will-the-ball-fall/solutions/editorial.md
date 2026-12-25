## Follow each ball row by row

A ball's path looks tangled: it zigzags through a box full of mirrors. The hard part is saying exactly when it gets stuck.

Look at one ball in one row. It lands in column `col`, and the mirror there gives its sideways move: `step` is `1` or `-1`. So it is sent to column `nxt = col + step`. Only two things can stop it:

- **A wall.** Column `nxt` is outside the box.
- **A V.** The mirror in column `nxt` holds the other value, so it sends the ball straight back.

If neither happens, both mirrors slope the same way. The ball slides past them and drops into the next row, in column `nxt`. **So a ball gets through a row only when `nxt` is inside the box and `grid[row][nxt]` equals `step`.** One comparison with the next cell finds every V.

Now repeat that check for each row. Each ball is followed alone, because the balls never affect each other. Playing out the rules one move at a time like this is called simulation.

The picture below runs it on the second example, one ball and one row at a time. In the box, a move between two cells of the same colour gets through. A move between two colours is a V. Watch ball 1, the only one that gets out.

<figure data-figure="each-ball"></figure>

Balls 2 and 3 meet the same V from its two sides. Ball 1 goes right, then left, and leaves from the column it started in.

### Why it is correct

After each row, `col` is the column where the ball drops into the next one. That is true at the top, where the ball starts in its own column. The two checks cover the only ways a row can stop a ball, so it stays true row after row. After the last row, `col` is where the ball leaves.

### Two slips to avoid

The V is easy to forget, because the ball is still inside the box. The picture below checks only the walls, on a box holding `1` and then `-1`. It lets both balls out, but both are stuck.

<figure data-figure="walls-only"></figure>

The left wall needs its own check too. In Python, column `-1` is not an error: it reads the last cell of the row. On `[[-1, 1, -1], [1, 1, 1]]`, ball 0 is sent past the left wall. The last cell of that row is also `-1`, so without the check the ball seems to get through.

### Cost

There are `n` balls, and each passes through at most `m` rows. Each row takes constant work, so the time is O(m × n). A stuck ball stops early, which only makes it faster. Beyond the box, only the answer list grows, so the space is O(n).
