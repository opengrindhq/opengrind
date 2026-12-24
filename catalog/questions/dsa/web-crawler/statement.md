You are given the address of a web page, `start_url`, and a `parser` that lists the links on any page. Return every page you can reach from the start by following links, using only pages on the start's host.

An address is `http://`, then a host name, then an optional path that begins with `/`. The host is the text between `http://` and the next `/`, or up to the end of the address if there is no other `/`. Two addresses are the same page only when their text is exactly the same.

<figure data-figure="question"></figure>

The parser has one method, `get_urls(url)` (`getUrls` in Java, C++ and JavaScript). It returns the links on that page. A page may list the same link twice, and a page with no links gives an empty list.

Never follow a link to another host. Call the parser at most once for each page.

The start page is always part of the answer. List each address once, in any order.

## Constraints

- Every address begins with `http://`, followed by a host name.
- A page has at most 1,000 links.
- At most 1,000 pages can be reached on the start's host. The parser allows at most 1,000 calls.
