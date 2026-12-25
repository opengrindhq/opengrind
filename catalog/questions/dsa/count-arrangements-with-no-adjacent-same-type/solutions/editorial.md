## Try every row

One good row is easy to build. The question asks how many there are, and that number grows fast.

The simplest way is to build them all. Go from left to right. At each place, try every type that still has balls left and differs from the last ball placed. When no balls are left, count one good row.

The picture below does this for two A and two B. Read the letters down the branches to see each row.

<figure data-figure="every-row"></figure>

Nothing is missed, because every allowed choice is tried. Nothing is counted twice, because two different paths spell two different rows.

The trouble is that every row is visited one at a time. Five balls of each type already make 7,188 rows, and fifteen of each make about 2.8 trillion. Each place has at most three choices, so the time is O(3^(a + b + c)). The space is O(a + b + c), one call for each ball placed.

## Count by smaller rows

Do we need to know a whole row to finish it? The picture below compares three starts made from the same balls. Watch the purple column.

<figure data-figure="same-ending"></figure>

The next ball depends on two things only: how many of each type are used, and the type of the last ball. Starts that agree on both can be finished in exactly the same ways. So we keep one count for all of them and never list the rows.

Now work backwards from the last ball. Take the last A off a good row. What is left is a good row with one A fewer, and it ends in B or C. The other way round, any such row can take an A. So the rows ending in A are the sum of two smaller counts. B and C work the same way.

The picture below fills these counts for one ball of each type. Each line uses more balls than the lines it reads from.

<figure data-figure="table"></figure>

This is dynamic programming: each count is worked out once, from smaller counts that are already final.

### Why it is correct

A good row has exactly one last ball, so it falls in exactly one box. Taking that ball off gives exactly one shorter row. So every row is counted once, and the three boxes on the last line add up to the answer.

One-ball rows need care. Nothing comes before the only ball, so the two boxes it adds hold 0. The code adds 1 there by hand, once for each type.

A question with no good row needs no special case. The next picture uses three A balls, and the zeros come out by themselves.

<figure data-figure="no-row"></figure>

### Two ideas that go wrong

**Starting as if an A came first.** The rule compares a ball with the one before it, and the first ball has none. This code loses every row that starts with A. With a single A ball it returns 0, not 1. The picture uses two A and two B, where it returns 1, not 2.

<figure data-figure="blocked-start"></figure>

**Always placing the type with the most left.** This builds one row well, but it never looks at the others. So it can only return 1 or 0.

<figure data-figure="one-row"></figure>

### Cost

There is one line for every choice of 0 to `a`, 0 to `b` and 0 to `c`, and three sums on each. That is O(a · b · c) time and space when all three types are given. At fifteen of each it is 4,096 lines, in place of trillions of rows. The counts pass 32 bits, so keep them in 64-bit integers.
