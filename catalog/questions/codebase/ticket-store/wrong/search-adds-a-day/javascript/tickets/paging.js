'use strict';
// Splitting a list of results into the pages the shop shows.

/** The first and last positions, counting from 0, on page `page` of `size` results. Pages count from 1. */
function pageBounds(page, size) {
    const first = (page - 1) * size;
    const last = first + size - 1;
    return [first, last];
}

/** The items on one page. A page past the end, or a page or size below 1, is empty. */
function pageOf(items, page, size) {
    if (page < 1 || size < 1) return [];
    const [first, last] = pageBounds(page, size);
    return items.slice(Math.min(first, items.length), Math.min(last + 1, items.length));
}

module.exports = { pageBounds, pageOf };
