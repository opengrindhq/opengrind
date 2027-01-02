## Delete the rows that fail

The task is short, but it hides two slips. One is losing a row while the list changes under you. The other is comparing text as if it were numbers.

The direct way is to edit the list itself. Look at the rows in order. When a row fails the test, delete it and move every later row one place forward, so there is no gap.

The picture below does this on the first example, which keeps the rows with `12` in column 1. Watch the purple rows: each one had to move.

<figure data-figure="delete"></figure>

After a deletion, look at the same place again. A row that was not tested yet has just moved into it. If you step forward instead, you skip that row. On test `no-match`, that slip keeps the row `["c", "d"]`, but the answer is an empty list.

With the repeated look, this is correct. Every row is tested, and the rows that pass never change order.

The cost is in the moving. With `n` rows, one deletion can move almost all of them. If 100,000 rows all fail, that is about 5 billion moves. So it takes O(n²) time. It edits the list it was given, so it needs only O(1) extra space.

## Single pass over the rows

Whether a row stays depends only on its own chosen cell. So nothing has to be deleted or moved. Start an empty result, go through the rows once from the top, and add each row that passes.

The picture below runs this on the same example. Watch the result: each passing row goes to the end, whole and unchanged.

<figure data-figure="one-walk"></figure>

### The four tests

The operator only decides how to compare the cell with the value. `EQ` is plain equality. `INCLUDES` asks whether the value appears anywhere in the cell, not only at the start. In test `contains-middle`, the value `an` is inside `banana`, so that row stays. An empty value is inside every cell.

`LT` and `GT` use text order. Compare the two texts from the left. The first characters that differ decide. If one text ends before any difference, the shorter one comes first.

The picture below shows this on the fourth example, where the cells look like numbers. Watch which characters decide.

<figure data-figure="text-order"></figure>

Python, C++ and JavaScript compare these strings this way with `<` and `>`. Java uses `compareTo`. Do not turn the cells into numbers first. In test `text-not-number`, the cell `9` comes after `20`, so it is kept. As numbers, 9 is less than 20, and the row would be lost.

### Why it's correct

Each row is tested exactly once, on the cell the question names, so no row is missed or kept by mistake. Rows join the result in the order they are read, which is the original order.

An equal cell passes neither `LT` nor `GT`. Test `lt-boundary` catches a `<=` written by mistake: it has two rows with `b`, and the value is `b`.

### Cost

Each row needs one comparison on a cell of at most 10 characters, so the time is O(n). The result can hold all `n` rows, so the space is O(n).
