## Pattern

Breadth-first search on a graph you can't see in advance: pages are nodes, links are arrows, and reading a page shows its arrows.

## Key insight

Reading a page twice tells you nothing new. So a page joins the list once, the first time a link leads to it, and only if its whole host matches the start's.

## Questions that lead there

1. Show `question`. You know only the start page. How do you find out what else is there?
2. Reading one page gives you several links, but you can read only one page at a time. Where do the others wait?
3. What if you add every link on the host to that list? Show `no-record`, then step through it. What do the pink pages do?
4. Will that list ever run out? What would you check before adding a link?
5. Show `crawl` at its start, then step through it. Before each stage, ask: does this link join the list or not?
6. Why is the ads page never read? What happened to the sale page, and is that right?
7. No page is waiting. How do you know that no page on the host was missed?
8. How do you decide whether two addresses share a host? Show `hosts`, then step through it.
9. How many times is each page read, and each link checked?

## Traps

- **Keeping no record.** Ask what happens when two pages link to each other. Let them run `cycle-back`.
- **Comparing only the beginning of the host.** Ask whether a longer name can begin the same way. Let them run `prefix-trap`.
- **Listing only the start page's links.** Ask who reads the pages it links to. Let them run `chain-of-three`.
- **Reading other hosts and removing them at the end.** Ask what a page elsewhere could link back to. Let them run `other-host-only`.
- **Recording a page only when it is read.** Ask what happens if a second link to it turns up first. Let them run `repeated-links`.

## Prerequisites

- Graphs as nodes and arrows.
- A list read from the front while it grows at the end, and a set for fast lookups.
- Cutting a string at a character.
