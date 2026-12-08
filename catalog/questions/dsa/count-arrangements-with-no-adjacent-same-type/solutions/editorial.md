## Try every row

Build the row from left to right. At each step, place a ball of any type that still has balls left and differs from the last ball placed. Every finished row is one valid answer, so counting the finished rows gives the result.

This is correct but slow. The number of valid rows grows very fast. With 15 balls of each type there are far too many to visit, so the time is exponential in the total number of balls.

## Count by smaller rows

Whether a ball may come next depends only on two things: how many balls of each type are still unused, and which type was placed last. So count rows for each pair of counts and last type. Call the count ways[x][y][z][t]: the number of rows using x A's, y B's and z C's that end with type t.

A row ends in A only if the ball before it was a B or a C. So ways[x][y][z][A] is ways[x-1][y][z][B] plus ways[x-1][y][z][C]. Rows made of a single ball have nothing before them, so they are added as a base case. The answer adds up the three ending types for the full counts.

On one ball of each type, after the counts (1,1,0) the table holds AB, which ends in B, and BA, which ends in A. No row ends in C yet. Adding one C, the rows ending in C are both of these with C appended: ABC and BAC, so 2. For the rows ending in A, the counts before are (0,1,1): CB ends in B and BC ends in C, giving BCA and CBA, so 2. By the same steps the rows ending in B also number 2. The total is 6.

Time is O(a * b * c) and the table takes the same O(a * b * c) space, since each entry is constant work.
