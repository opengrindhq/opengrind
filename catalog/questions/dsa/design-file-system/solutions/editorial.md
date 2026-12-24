## Replay the history on every call

A create depends on what came before it. Its path must be new, and its parent must already be there. So the file system has to remember which creates worked.

The simplest memory is a list of those creates, in order. On every call, go through the list from the start and rebuild a table: each path that exists, with its value. Then answer the call from the table.

The picture below runs the fourth example, one call at a time. Each row of the grid belongs to one call. Its tinted cells are the earlier creates that call had to do again.

<figure data-figure="replay"></figure>

It is always right, because the table is rebuilt from exactly the creates that worked. But the last two reads build the very same table twice. After 10,000 creates that all work, about 50 million old creates have been done again.

One call costs O(entries × L) time, where `entries` is the number of paths created and L is the length of a path. The list takes O(entries × L) space.

## Map from full path to value

The table never needed rebuilding. A failed create changes nothing, a read changes nothing, and a create that works adds one entry. So keep one table from call to call. A table that finds an entry by its key in one lookup is called a hash map. Here the key is the full path.

The parent is easy to find too. It is the same text, cut at its last slash. So a create needs at most two lookups:

1. Is `path` already in the map? Then return `false`.
2. Is the parent in the map, or is it the root? If neither, return `false`. Otherwise store the value and return `true`.

The picture below makes the same seven calls. Watch where the cut falls, and whether the part before it is in the table.

<figure data-figure="lookups"></figure>

`/us/ny/nyc` is refused the first time, because `/us/ny` is missing. The same call works once `/us/ny` is there. A read is one lookup of the whole path. `/ny` is not found, even though `/us/ny` ends the same way.

### Why checking only the parent is enough

`/us/ny` got into the map only because `/us` was already there. Nothing is ever deleted. So if a parent is in the map, every path above it is too.

The root is the one exception. No call creates it, so it is never in the map. A path with only one slash has the root as its parent, and the code lets it through. Forget that, and even the first create of `/x` fails, as the `one-level` test shows.

The other slips are about what a failed create leaves behind. Skip the parent check and `gap-refused` accepts a path with a gap above it. Store the value before checking and `second-create-keeps` loses the first value.

### Cost

Hashing, cutting and comparing a path all read its letters. So each call takes O(L) time on average, however many paths are stored. L is at most 100 here. The map stores each path in full, so the space is O(entries × L).
