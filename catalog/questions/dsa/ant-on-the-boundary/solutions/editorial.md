## Walk from the start every time

The moves tell us how far the ant goes each time. They don't tell us where it is. And where it is at the end of each move is all we need.

The boundary is position 0. After some moves, the ant's position is the sum of those moves. So for each move, add up everything from the first move to this one. If the sum is 0, count one.

The picture below does this for the fourth example. Each step fills one row with the moves so far, and the last column says where they end.

<figure data-figure="add-again"></figure>

The ends are 3, -2, 0, 4 and 0. Two of them are on the boundary, so the answer is 2.

Now look at any row and the row above it. They hold the same moves, except for one new move at the end. We add the same numbers again and again. For 100 moves that is 5,050 additions. This is O(n²) time. It keeps only a sum and a count, so it is O(1) space.

## Track the position

The ant doesn't go back to the start before each move. It moves from where it already is. So the next position is the last position plus one move, and nothing else needs adding up.

Keep one number, `position`, starting at 0. For each move, add it to `position`, then check whether `position` is 0. A sum that grows by one entry at a time like this is called a running sum, or a prefix sum.

The picture below walks the same example. Watch where each arrow starts: it is always the place where the last one ended.

<figure data-figure="one-walk"></figure>

### Why it's correct

`position` starts at 0, where the ant starts. Each move changes both by the same amount, so they stay equal after every move. The check runs once after each move, so every end on the boundary is counted once.

### What not to count

Look at the second move in the picture, from 3 to -2. The ant passes over the boundary but ends two units beyond it. Code that also counts a change of side would count this move. On `nums = [2, -3]` it returns 1, and the answer is 0.

The start doesn't count either, so add the move first and check second. Code that checks before it adds returns 1 on `nums = [7]`, where the ant leaves and never comes back.

### Cost

Each move takes one addition and one check, so this is O(n) time. We store only the position and the count, so it is O(1) space. Every move can change the answer, so no solution can skip reading one.
