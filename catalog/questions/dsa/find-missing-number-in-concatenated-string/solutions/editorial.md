## Why not list every split

Each split is a choice of where the next piece ends. Trying every split is correct. Because each next number must be one or two more than the last, a plain search stays small too. Here is a table that counts the splits instead of walking each one.

## Count the splits with a table

The value of a piece depends only on where it ends and how long it is. So the state after reading some pieces can be described by two numbers: the position where the last piece ends, and that piece's length. Only six lengths are possible, so there are O(n) states.

For each state, look at the next piece. It has at most six possible lengths. If it is one more than the last value, it is a normal step. If it is two more and no skip has been used yet, it is the skip. Working from the right end of the string, we count how many ways the rest can finish, capped at 2, and which skipped value they give. Then we try each possible first piece. If exactly one working split is found, return its skipped value. Otherwise return -1.

## Walk through 8911

The pieces 8, 9 and 11 work: the step from 9 to 11 is two, so 10 is left out. The other splits fail. Reading 89 then 11 goes down, and reading 891 then 1 goes down too. So exactly one split counts, and the answer is 10.

The table has one entry per position, length and skip count, and each entry looks at six lengths. That makes the work O(n) time and O(n) space.
