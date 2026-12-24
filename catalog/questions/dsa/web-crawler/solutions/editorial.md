## Keep one list, and add each page once

You can't see the whole site. The only way to learn about a page is to read one that links to it.

### Follow every link

So keep a list of pages to read, with the start page in it. Read the next page in the list, and add its links to the end. Skip a link to another host. Repeat until no page is waiting.

The picture below runs this on the fourth example. Watch what the pink pages do to the list.

<figure data-figure="no-record"></figure>

Pages link back to each other, so the same pages keep coming back. This crawl never ends. On `cycle-back`, two pages that link to each other are enough to trap it.

### Check the list before adding

A page's links don't change during the crawl. Reading a page a second time tells us nothing new. So a page needs to join the list only once, the first time any link leads to it.

Now every link gets two checks before it is added. Is it on the start's host? Is it new to the list? The picture below runs the same example with both checks.

<figure data-figure="crawl"></figure>

Searching a long list for every link would be slow. The code also keeps a set of the same addresses, called `seen`, which answers "is it there?" in one step.

Pages are the nodes of a graph, and links are its arrows. Reading them in the order they were found, first in and first out, is called breadth-first search. Taking the newest page first instead, a depth-first search, gives the same pages in another order.

### Compare the whole host

It is tempting to check only that a link's host begins with the start's host name. The picture below shows the two hosts of `prefix-trap`.

<figure data-figure="hosts"></figure>

So cut the host out first: drop `http://`, then keep everything before the next `/`. If there is no `/`, keep it all. Then compare the two hosts for equality.

### Why nothing is missed

Suppose a page can be reached on the host, but it is not in the list. Follow the links to it from the start page. At some point, a page in the list links to a page that is not. But we read every page in the list and checked all its links, so that page would have been added.

Nothing extra gets in either. In the example, only the ads page links to `/sale`. We never read a page on another host, so `/sale` stays out. A crawl that reads every page and throws out other hosts at the end gets this wrong. `other-host-only` catches it.

Record a page when you add it, not when you read it. Otherwise two links can add the same page before its turn comes. On `repeated-links`, that mistake returns one page twice.

### Cost

Say the crawl lists `p` pages, with `l` links on them in all. Each page is read once and each link is checked once, so it takes O(p + l) time. The list and the set hold `p` addresses each, so it is O(p) space, not counting the links the parser hands back.
