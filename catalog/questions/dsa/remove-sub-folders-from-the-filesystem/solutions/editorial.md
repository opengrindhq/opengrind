## Check each folder against the whole list

A folder goes if the list holds some folder around it. But that folder can be anywhere: earlier, later, or not there at all.

The simplest plan is to look. For each folder, go through the whole list. If the folder begins with another path plus a slash, it lies inside that one, so drop it and stop looking. If nothing in the list contains it, keep it.

The slash matters. `/apple` begins with the text `/app`, but it is a different folder. It doesn't begin with `/app/`.

The picture below runs this on `["/app/log", "/apple", "/app", "/apple/pie", "/app/bin"]`. Watch the rows of the folders that stay.

<figure data-figure="every-pair"></figure>

It is correct, because every folder that could contain another is tried. But a folder that stays is checked against the whole list. With 40,000 folders that is up to 1.6 billion checks.

That is O(n² × L) time, where L is the longest path, since one check may read a whole path. The answer takes O(n × L) space. We need to know where a folder's parent would be, without searching.

## Sort, then check against the last folder kept

Sort the paths as text. A path is the start of every path inside it, so a parent always comes before its subfolders.

They also come straight after it. `/app/bin` and `/apple` both begin with `/app`. The next character is a slash in one and a letter in the other. A slash sorts before every letter and digit, so everything inside `/app` comes before `/apple`.

So go through the sorted list once and remember the last folder kept:

- **The path begins with that folder plus a slash.** It lies inside, so drop it.
- **It doesn't.** The folders inside the last one kept are over. Keep this path, and compare the next ones with it.

The picture below runs this on the same five folders. Watch the character after `/app` in the rows that follow it: a slash is green, and a letter ends the group.

<figure data-figure="walk"></figure>

Each folder after the first takes one check, so there are four here. The first approach needed 18.

### Why one check is enough

Could a folder kept earlier contain this path? No. Its subfolders sit together right after it, and we only moved on when they ended. So the last folder kept is the only one that could contain the next path.

### The easy slip

Compare with the last folder kept, not with the row above. The row above may be a folder we dropped. The picture below makes that mistake on the same list.

<figure data-figure="neighbour"></figure>

`/app/bin` and `/app/log` sit side by side, and neither contains the other. So `/app/bin` is dropped, rightly, but `/app/log` is compared with `/app/bin` and stays by mistake, though it lies inside `/app`.

### Cost

Sorting makes O(n log n) comparisons, and each may read L characters. That is O(n × L × log n) time. The single pass adds O(n × L). The sorted paths and the answer take O(n × L) space.
