## Read the pages in waves, and stay on one host

Treat the pages as a graph. Each page is a node, and each link is an edge. The crawl must list every node reachable from the start, but only nodes whose host is the start's host.

The approach is a breadth-first search. Keep a list of addresses waiting to be read, which starts with the start address. Take the next address from the list, ask the parser for its links, and check each link. A link is added only if it is on the start's host and has not been listed before. Then the crawl moves on to the next address in the list. When the list has no unread address left, every reachable page on the host has been listed.

The host of an address is the text between `http://` and the first slash. Comparing the whole host, rather than its start, keeps a host like `alpha.testing.test` out of a crawl of `alpha.test`.

A page is listed once, so repeated links cost only one check. Each page on the host is read once, so the parser is called once per page.

Walk through example-1. The start is `http://alpha.test/`. Its first link, the docs page, is new and on the host, so it is listed. The beta link is on another host and is skipped. The second copy of the docs link is already listed. Next the docs page is read. Its link back to the start is already listed, and its api link is new, so it is listed. The api page has no links, and the list is empty. The answer has three addresses.

The time is O(p + l), where p is the number of pages on the host and l is the number of links read from them. The space is the same, for the list and the set of addresses seen.
