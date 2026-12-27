## Pattern

A hash map with a doubly linked list. The map finds a page in one step. The list keeps pages in order of last use, so the page to remove is always at one end.

## Key insight

A request changes the last use of one page only. That page now has the newest use, so it goes to the end of the line and the rest keep their order. The page unused the longest is then always at the front, with no scan.

## Questions that lead there

1. Show `question`. Which of these requests must be faults, whatever we do?
2. When memory is full and a new page comes, what do you need to know about each page in memory?
3. How could you write that down in the simplest way? Show `scan`, then step through it.
4. At position 3, page 5 is already in memory. What changes, and which later choice depends on it?
5. How many last uses does one fault read when memory holds 10,000 pages? What about 100,000 requests?
6. After one request, how many pages have a new last use? Where would that page stand if the pages were sorted by last use?
7. So where is the page to remove? Show `line-up`, then step through it.
8. At position 5, page 5 leaves the middle of the line. What must you find, and what must you change, to take it out without a scan?
9. What if a hit changed nothing? Let them guess the count for requests 1, 2, 1, 3, 1 with room for two. Then show `arrival-order` and step through it.

## Traps

- **A hit that changes nothing.** Ask: "This page was just used. Is it still the first to go?" Let them run `fifo-trap`.
- **Removing a page while there is still room.** Ask how many pages are in memory before the third request, and how many fit. Let them run `room-to-spare`.
- **Removing before checking for a hit.** Memory is full, but the page asked for is already there. Ask whether anything needs to leave. Let them run `example-2`.
- **Removing from the wrong end.** Ask which end holds the page just used. Let them run `recent-saved`.
- **Reading page 0 as "not found".** This happens when the code tests the value it stored, the page or a position, and not whether the page is there. Position 0 reads as "not found" too. Let them run `zero-pages`.

## Prerequisites

- Hash maps: finding a key's entry in one step on average.
- Linked lists: taking a node out when you already hold it.
