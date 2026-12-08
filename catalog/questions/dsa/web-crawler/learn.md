## Pattern

A graph whose nodes are pages, found by following links from one start. The graph is only partly visible: each node reveals its neighbours when it is read, and each page is read once.

## Key insight

Keep a record of every page you have listed, and a waiting list of pages not yet read. A page is added once, the first time it is linked, so repeated links and cycles cannot cause endless reading.

## Questions that lead there

- Where do the addresses you can reach come from, and what does reading one page tell you?
- If two pages link to the same address, how many times should it appear in the answer?
- How do you know which links to follow, and how do you check that one is on the start's host?
- In what order should the pages be read, and why does the order matter for the calls to the parser?

## Traps

- `prefix-trap`: a check that only compares the start of the host name follows a host that merely starts with the same letters.
- `chain-of-three`: a crawl that reads only the start page misses the page two links away.
- `other-host-only`: a crawl that follows links to any host reads a page that is not on the start's host.

## Prerequisites

Graph traversal, lists and sets, and reading strings by position.
