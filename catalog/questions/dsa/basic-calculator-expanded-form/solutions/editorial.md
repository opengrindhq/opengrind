## Expand as you read

A calculator keeps one number as it reads. Here some variables have no value, so `x * 2` can't become a number. The hard part is what to keep instead.

Look at `x * 2 + y * x - 4` when `y` is 3. The parts `2 * x` and `3 * x` can be added, because both hold the single name `x`. The `4` holds no names, so it stays apart. Two terms can be added exactly when they hold the same names.

So keep a table. Each row has a list of names and a coefficient, the number in front of them. A plain number has an empty list, written `[]`. A known variable is just its value, so it never becomes a name.

The picture below reads the first example. Watch the `[x]` row when the second part arrives.

<figure data-figure="like-terms"></figure>

### Multiply two tables

To multiply, every row of one table meets every row of the other. Join the two lists of names and multiply the two coefficients. When two pairs give the same names, they add into one row. The picture below does this for `( a + 1 ) * ( a + 1 )`.

<figure data-figure="pairs"></figure>

The joined names must be sorted. `b * a` and `a * b` are the same product, but a table sees `[b, a]` and `[a, b]` as two different keys. Here is a version that forgets to sort, on `b * a + a * b`.

<figure data-figure="unsorted"></figure>

### Read the expression

Now the order of the work. Three small functions share one position in the tokens, and each returns a table:

- `factor` reads a number, a name or a whole bracket.
- `term` reads factors joined by `*` and multiplies their tables.
- `expr` reads terms joined by `+` or `-` and adds or subtracts their tables.

`expr` asks `term` for each part, so every `*` is done before the `+` beside it. At a `(`, `factor` calls `expr` again for the inside. The work outside waits until the `)`. This way of reading is called recursive descent.

The picture below fills in the table of each part of the third example.

<figure data-figure="parts"></figure>

### Write the terms

Drop every row whose coefficient is 0. This is done once, at the end, because a later part could still change the row. Then sort the rows: longer lists of names first, and equal lengths by comparing the names in order. `z * m` is stored as `[m, z]`, so it sorts by `m`.

### Why it's correct

Each table equals its part of the expression. That holds for a number and a name, and adding or multiplying two tables follows ordinary algebra. So it holds for the whole. Sorted names give each product one row only, so no two rows of the answer are like terms.

### Cost

The number of rows decides the cost. Multiplying a table of `p` rows by one of `q` rows makes `p × q` of them. Say `N` rows are written in all, each with at most `d` names. Sorting the names in each row and sorting the rows at the end takes O(N · d · log N) time. The tables take O(N · d) space.

`N` can be large. Multiply `k` brackets like `( a + b )`, each with new names, and the answer itself has 2 to the power `k` terms. No method can avoid writing those out.
