A program asks for pages one at a time, and `pages` lists the page numbers in that order. Memory holds at most `capacity` pages and starts empty.

Serve each request like this:

- If the page is already in memory, nothing is loaded. The page counts as used now.
- If it is not in memory, that is a **page fault**: the page is loaded, and counts as used now.
- If memory is full when a page must be loaded, first remove the page that has gone unused the longest.

This removal rule is called LRU, short for least recently used. Return the total number of page faults.

<figure data-figure="question"></figure>

## Constraints

- `1 <= pages.length <= 10^5`
- `1 <= capacity <= 10^4`
- `0 <= pages[i] <= 10^9`
