## Store only the cells that were set

A cell is known by its name, such as `B3`. Two things need care: finding its number from that name, and giving 0 for a cell nobody has touched.

The plain way is to build the whole sheet as a grid of zeros. Then `B3` must be turned into a column and a row before every read or write. That works, and each call is quick. But a sheet with 1,000 rows needs 26,000 slots, even if only one is ever used.

We don't need the slots. A cell that was never set always counts as 0, so its missing entry already tells us its value. We only have to store the cells that were set.

So keep one entry for each set cell: its whole name, and its number. A structure that finds a value from a key like this is a hash map. Many languages call it a dictionary.

- Setting a cell writes its entry. An old number is replaced.
- Resetting a cell removes its entry, if it has one.
- Reading a cell looks for its entry, and takes 0 when there is none.

The picture below runs the first example. Watch the right side: it never holds more than one entry.

<figure data-figure="kept"></figure>

### Reading a formula

Drop the `=` sign, then split the rest at the `+` sign. That leaves two terms, and the first character of a term says what it is. A digit starts a number, which stands for itself. A letter starts a cell name, which we look up.

The next picture reads the three formulas of the second example. Watch for `A1`. It has no entry in the first formula, and it has one in the second.

<figure data-figure="terms"></figure>

### Why it's correct

Each name has at most one entry, and that entry holds the last number set. A reset removes it, and so the cell reads as 0 again. Every read therefore gets what the cell holds now. Formulas are never stored, so no old total can go out of date.

All of this depends on using the whole name. A row number can have up to four digits. Suppose we keep only the first two characters of each name. Then `A1` and `A10` share one entry. The picture below shows that mistake on `trap-two-digit-rows`.

<figure data-figure="cut-name"></figure>

The first formula returns 6, but the answer is 0. The second returns 4, but the answer is 8.

### Cost

Setting or resetting a cell touches one entry, which takes O(1) time on average. A formula has two short terms, so it is O(1) as well. The space is O(k), where `k` is the number of cells set at the same time. The number of rows is never needed, because every name we are given is on the sheet.
