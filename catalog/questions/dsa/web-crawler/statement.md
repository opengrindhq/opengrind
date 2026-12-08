Given a start address and a parser that can list the links on any page, return every address you can reach from the start that stays on the start's host.

An address starts with `http://`, then a host name, then an optional path that begins with `/`. The host is the text between `http://` and the first `/`, or the end of the address if there is no `/`. Two addresses are the same page only when their text is exactly the same.

The parser has one method, `get_urls(url)`, which returns the links on that page. It is called `getUrls` in Java, C++ and JavaScript. A link that is not on the start host is never followed, and its page is never read. Every page is read at most once.

Return the addresses in any order. The start address is always part of the answer.

## Constraints

- The start address is an `http://` address on a host name.
- Each page has at most 50 links.
- At most 1,000 pages lie on the start's host, so `get_urls` is called at most 1,000 times.
- Links can repeat, and pages can link back to earlier pages.
