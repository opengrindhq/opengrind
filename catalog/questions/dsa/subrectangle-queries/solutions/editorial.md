## Write every cell on each update

An update can change thousands of cells, but a read asks about only one.

The plainest way keeps the grid up to date. An update goes through its block and writes the new value into each cell. A read is then one look. The picture below walks the first example, one call at a time. Watch how many cells turn orange.

<figure data-figure="every-cell"></figure>

It is correct, because the grid always holds the current values. A read takes O(1) time. An update takes O(rows × cols) at worst, when its block is the whole grid. The space is O(rows × cols) for the grid.

With 500 calls on a 100 by 100 grid, that is at most 5 million writes. That fits these limits. But most of those cells may be painted over before anyone reads them.

## Leave the grid alone on each update

Four corner numbers and a value say everything about an update. So keep that as one entry in a list, and don't touch the grid. The work waits until someone reads a cell.

The picture below makes the same calls. The list is drawn as a pile, with the newest entry on top.

<figure data-figure="pile"></figure>

A read now has to find the right entry. Several blocks may cover the cell, and the last one painted is the one that shows. So start at the newest entry and go back. Stop at the first entry that covers the cell.

The next picture shows that walk on another test. The first read has to go down one entry. The second stops at the top.

<figure data-figure="look-back"></figure>

If no entry covers the cell, no update ever changed it. Then the starting grid has the answer.

### Why the first covering entry is right

Every entry we passed was newer, and its block missed the cell. So none of them painted over the entry we stopped at. Every entry we didn't look at is older, so whatever it painted here is covered now.

That argument needs the newest entry first. The picture below reads from the oldest one instead.

<figure data-figure="oldest-first"></figure>

Two more slips are easy to make:

- **Checking only the newest entry.** It may miss the cell while an older one covers it. The test `old-covers-new-misses` catches this.
- **Leaving out the last row or column.** Both corners belong to the block, so compare with `<=` on all four sides. The test `bottom-right-corner` catches this.

### Cost

An update adds one entry, so it takes O(1) time, whatever the size of its block. A read may look at every entry, so it takes O(u) time after `u` updates. The space is O(rows × cols + u).

Reads got slower to make updates cheap. With 500 calls the worst mix is 250 updates, then 250 reads. That is at most 62,500 looks, against millions of writes. If updates are few and small and reads are many, the first way is the better choice.

A list of changes that is read back from the end like this is often called an update log.
