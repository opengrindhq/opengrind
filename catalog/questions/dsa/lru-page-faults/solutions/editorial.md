## Remember each page's last use and scan

Counting faults is easy. The hard part is choosing which page to remove, because every request changes which page has gone unused the longest.

The plainest way is to write down each page's last use. Keep a hash map, a table that finds a key's entry in one step on average. Each key is a page in memory, and its value is the position of that page's last request.

- On a hit, update the page's position.
- On a fault, add the page with its position. If memory is full, first read every position and remove the page with the smallest one. A smaller position means an older use.

The picture below runs this on the fourth example. Watch position 3: page 5 is a hit, so its last use changes from 0 to 3. That is why the next fault removes page 2 and not page 5.

<figure data-figure="scan"></figure>

It is correct, but each fault with full memory reads every page in it. With 10,000 pages in memory and 100,000 requests, that is close to a billion reads. For `n` requests and capacity `c`, it takes O(n × c) time and O(c) space.

## Ordered memory with move on hit

The scan looks for the smallest last use. If the pages already stood in order of last use, the answer would always be at one end.

That order is cheap to keep, because a request changes the last use of only one page. The page just requested now has the newest use of all. So it goes to the right end, and every other page keeps its place.

- On a hit, take the page out of its place and put it at the right end.
- On a fault with full memory, remove the page at the left end. Then put the new page at the right end.

The picture below runs the same example. The page marked "first to go" is the one a fault would remove next. Watch page 5: each hit takes it away from the left end or the middle.

<figure data-figure="line-up"></figure>

### What keeps the order

We need to find a page in one step, and take it out of the middle in one step. A hash map does the first. A doubly linked list, where each page links to the one before it and the one after it, does the second. The picture draws one arrow for each pair of links. Taking a page out changes only the links beside it.

Python's `OrderedDict` and Java's `LinkedHashMap` hold both parts in one structure. A JavaScript `Map` remembers the order its keys were added, so deleting a page and adding it again moves it to the end. The C++ code builds the pair by hand: a `list` of pages, and a map from each page to its place in that list.

### Why it is correct

The pages always stand from oldest last use to newest. Removing one page can't break that, and neither can adding the newest use at the right end. So the left end is always the page unused the longest.

The common mistake is to do nothing on a hit. Pages then stand in the order they came in, which is a different rule called first in, first out. The picture below runs that mistake on the `fifo-trap` test. It counts 4 faults where the answer is 3.

<figure data-figure="arrival-order"></figure>

### Cost

Each request does one lookup and moves, adds or removes at most two pages. That is constant time on average, so the whole run is O(n) time. Memory never holds more than `c` pages, so space is O(c).
