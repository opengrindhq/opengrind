## Rescan every project each round

Each round, look through the unfinished projects. Among those the cash covers, pick the most profitable one, finish it, and add its profit to the cash. Repeat up to k times, or stop when nothing is affordable. Each round scans all n projects, so the time is O(k × n). The space is O(n).

## Sort by capital, keep affordable profits in a max-heap (optimal)

Sort the projects by the capital they need. Each round, move every project that the current cash covers into a max-heap of profits. Then take the largest profit from the heap and add it to the cash. A project moved into the heap stays affordable, because cash never goes down, so it never has to leave. Each project enters and leaves the heap once, so the time is O(n log n + k log n). The space is O(n).

The greedy pick is right because the most profitable affordable project adds the most cash now, and more cash can only open up more choices later.

## Walk through example 1

Take k = 2, cash 1, profits `[4, 6, 3]`, and capital `[1, 1, 4]`. The first two projects are affordable with cash 1, and they go into the heap. The heap gives up the 6, so the cash becomes 7. The third project, which needs 4, is now affordable, and it joins the heap with its profit of 3. The heap holds 4 and 3 and gives up the 4, so the cash becomes 11. The answer is 11.
