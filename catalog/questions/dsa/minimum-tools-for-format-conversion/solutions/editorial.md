## Breadth-first search over formats

One format can be listed by many tools, and the first tool you see may lead the long way round. We need the fewest tools, and we also need to say which ones they are.

A tempting start is to take the first unused tool that lists the format we hold, and keep going. The picture below runs that on the fourth example. Formats and tools are both boxes, and a line joins each tool to every format it lists.

<figure data-figure="first-tool"></figure>

It took three tools where two were enough, because it never tried the other tool at `doc`. On `dead-end-trap` it does worse: its first tool leads nowhere, and it can't go back.

Trying every order of tools would be correct, but the number of orders explodes. Nearly all of that work is repeated, since many orders pass through the same format.

### Finish everything near before anything far

Work outward from the source instead. First find every format one tool away. From those, find every format two tools away, and so on. When a format turns up for the first time, all the nearer ones have been found already. So its first route uses the fewest tools.

This also means each tool is worth using only once. The first time we meet a tool, it reaches every format it lists. Meeting it later can't add anything.

To keep the order, put each new format in a queue, a line where the first in is the first out. To find a format's tools quickly, build a hash map from each format to the tools that list it. For each new format, note the format it came from and the tool that reached it.

Step through the picture below. Watch what happens at tool 3: it offers a longer way to `pdf`, and arrives too late.

<figure data-figure="search"></figure>

Searching in this order, nearest first, is called breadth-first search, or BFS.

### List the tools

The search leaves one note for each format. A note points back, to the format before it. So start at the target, read its note, pick up the tool, and move to the format before. Stop at the source.

<figure data-figure="trace"></figure>

The tools come out last first, so reverse the list. Without that, the first example gives `[2, 1, 0]`, and tool 2 doesn't even list `pdf`.

### Why it's the fewest

Formats leave the queue in order of tools used. A format that took `d` tools only adds formats that take `d + 1`, and those join behind everything already waiting. So no format is ever noted with more tools than it needs, and a note is never replaced.

Going deep first breaks this. On `cycle-back` it finds the route through tools 0, 1 and 3, but tools 2 and 3 are enough.

If the source is the target, the answer is an empty list, and we can return it at once.

### Cost

Let L be the number of formats listed, over all tools. Building the map reads each listing once. The search reads each format's list of tools once, and each tool's list of formats once. That is O(L) time, at most 200,000 listings here. The map, the notes and the queue take O(L) space.
