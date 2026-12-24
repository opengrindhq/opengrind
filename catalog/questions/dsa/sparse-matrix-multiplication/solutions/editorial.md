## Triple loop

Each cell of the answer needs a whole row of `mat1` and a whole column of `mat2`. In a sparse matrix, nearly all of those numbers are zero. The hard part is to avoid spending time on them.

Start with the rule as it is written. For each cell of the answer, multiply its row by its column and add the products. The code is three loops: `i` picks the row, `j` picks the column, and `x` walks along both.

The picture below does this for the fourth example. Watch the lower grid. Each step tints one column of products, and that column adds up to one cell.

<figure data-figure="every-product"></figure>

The answer is right, but look at what it cost. The loops formed 24 products, and 20 of them have a zero in them. Those 20 changed nothing.

### Cost

There are `m × n` cells, and each takes `k` products, so this is O(m × k × n) time. At the largest sizes that is a million products, which is fast enough here. The answer takes O(m × n) space.

Its width comes from `mat2`. Taking it from `mat1` gives the wrong shape when the two widths differ, as in `edge-rectangular-tall`.

## Walk only the nonzero entries

A product with a zero in it adds nothing, so we never need to form it. The question is how to find the other products without looking at them all.

Change the order of the work. Take one number of `mat1`, in row `i` and column `x`. It only ever multiplies row `x` of `mat2`. The product with column `j` of that row goes into column `j` of the answer's row `i`. So one number of `mat1` explains one whole row of products.

That helps in two ways. If the number is zero, its whole row of products goes in one check. If it isn't, we need only the numbers in row `x` of `mat2` that aren't zero. We can list those once, before we start.

The picture below makes the lists. Watch that each number keeps its column.

<figure data-figure="keep"></figure>

Now read `mat1` one number at a time. Watch the products being crossed out, often a full row in a step.

<figure data-figure="walk"></figure>

Only 4 of the 24 products were formed. A matrix kept as a list of nonzero entries for each row is often called a compressed sparse row format.

### Why it's correct

Every product belongs to one number of `mat1` and one number of `mat2`. If either is zero, the product is zero, and leaving it out changes no sum. If neither is zero, the number of `mat2` is in its row's list. The walk finds it there and adds the product to the right cell, once.

Several products can land in the same cell, so add to the cell and never overwrite it. In the picture, 10 is already there when 6 arrives. Writing 6 over it loses the 10.

Check the right number for zero, too. The product uses row `x` of `mat2`, not row `i`. A check on row `i` drops a real product, and `edge-skip-by-wrong-row` returns 0 where the answer is 6.

### Cost

Making the lists reads all of `mat2`, which is `k × n` numbers. The walk reads all of `mat1`, which is `m × k` numbers, and then does one step for each product formed. So the time is O(m × k + k × n + products formed), plus O(m × n) to set up the answer.

If nothing is zero, every product is formed, and this is O(m × k × n) like the triple loop.

The answer takes O(m × n) space. The lists take O(k) plus one entry for each number kept.
