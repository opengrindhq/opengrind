## Try every start

What's hard here: a piece can be long enough and still lack one letter, and you can't tell where the shortest good piece starts.

So try every start. Walk right from it, counting letters, until the piece holds everything `t` asks for. Stop there, because going further only makes the piece longer. Keep the shortest piece found. Replace it only when a new one is strictly shorter, so ties go to the left.

The picture below runs this on `s = abxaaab`, `t = aba`. The grid has a cell for every piece of `s`: its row is the start, its column the end. Each step fills one row.

<figure data-figure="every-start"></figure>

It is correct, because every start gets its best piece. But each walk throws its counts away, and the next one reads most of the same letters again. With 100,000 letters that can be about 5 billion reads. The time is O(n²), plus the cost of counting `t` again for each start. The space is O(1), since there are only 52 different letters.

## Slide a window with counts

The insight: when a piece works, keep its counts. Drop letters from its left for as long as it can spare them, then carry on to the right.

To know what it can spare, keep one count for each letter. Start with the copies `t` asks for. Taking a letter in lowers its count, and dropping one raises it. So the count says how the window stands:

- above zero, the window still owes copies of that letter
- at zero, it has exactly enough
- below zero, it has copies to spare

Also keep `missing`, how many letters of `t` the window lacks in total. It changes only when a letter that was owed comes in, or one that isn't spare goes out. At zero, the window works, and we never compare whole tables.

In the picture below, watch the last steps. Both `x` and an `a` are below zero, so both are dropped.

<figure data-figure="counts"></figure>

When the left letter isn't spare, the window is as short as it gets for this right end. Measure it. Then give that letter up and move on. This technique is called a sliding window.

### Why nothing is missed

The picture below runs the same code beside the grid. Each step moves one end, or measures the window. Watch how each move settles many pieces at once.

<figure data-figure="window"></figure>

While the window lacks a letter, every piece inside it lacks that letter too, so they turn grey. When the window works, an earlier start or a later end only makes a longer piece, so those are crossed out. That start is finished, and `left` never has to move back. The grid holds 28 pieces. The window measures three, and those settle all the rest.

### The traps

Counts matter, not just which letters are there. On `s = bab`, `t = aa`, one `a` is not enough. The picture below shows it: no window ever works, so the answer is the empty string.

<figure data-figure="too-few"></figure>

Keep dropping while the left letter is spare. On `s = xaaxbc`, `t = ab`, dropping only one letter returns `aaxb`, but the answer is `axb`.

### Cost

Each letter of `s` comes into the window once and leaves at most once. Counting `t` takes one pass. So the time is O(n + m), for the lengths of `s` and `t`. The counts cover at most 52 letters, so the space is O(1).
