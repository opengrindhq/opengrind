## Build the full path for every line

A line shows only its own name. The rest of its path is spread over earlier lines, and most of the lines above it are not on that path.

The depth sorts this out. Keep the names on the path to the latest line. For a new line at depth `d`, keep the first `d` names and add the new one. Join them with slashes. If the line is a file, compare the length of that path with the best so far.

The picture below runs this on the fourth example. Watch the blue boxes: they are names copied from above.

<figure data-figure="whole-paths"></figure>

It is correct, but it writes the same names again and again. Put many files inside a directory with a very long name, and that name is copied for each file. For a listing of `L` characters, that is O(L²) time in the worst case. The split lines and the names take O(L) space.

## Keep one path length per depth

The question asks for a length, never for the path. A line's path is its parent's path, a slash and its own name. So the parent's length is all we need from above.

Which earlier lines can still be a parent? When a line at depth `d` arrives, every earlier line at depth `d` or deeper is finished. Nothing later can be inside it. That leaves at most one open directory at each depth above `d`, and the last of them is the parent.

So keep one length for each depth. For each line:

1. Drop the lengths at its depth and deeper.
2. Add the last length left, one for the slash, and the length of the name. A top-level line has no parent, so it is only the name.
3. For a file, compare the result with the best. For a directory, keep it.

In the picture below, watch the gray block grow. The directories still white above the current line are the ones on its path.

<figure data-figure="one-length"></figure>

Lengths are added at the end and dropped from the end, so this list is a stack. At `photo` two lengths go at once, because two directories were left behind. The deepest file, `a.c`, isn't the answer: `b.png` has a longer path with fewer names.

### Why the parent is always right

A line is at most one deeper than the line before it, and a file has nothing inside it. So when a line at depth `d` arrives, there is an open directory at every depth above it. After the drop, exactly `d` lengths are left, and the last belongs to the nearest line above at depth `d - 1`. That is the parent.

It is tempting to keep only one length, for the latest directory read. The picture below shows it go wrong on a small listing. The latest directory is deeper than the file, so it can't hold it.

<figure data-figure="latest-directory"></figure>

### Cost

Each character is read a fixed number of times, and each length is added and dropped at most once. That is O(L) time. The lengths take O(D) space, where `D` is the deepest level. Splitting the listing into lines first takes O(L) space. Reading one line at a time avoids that.
