"""Splitting a list of results into the pages the shop shows."""


def page_bounds(page, size):
    """The first and last positions, counting from 0, on page `page` of `size` results. Pages count from 1."""
    first = (page - 1) * size
    last = first + size - 1
    return first, last


def page_of(items, page, size):
    """The items on one page. A page past the end, or a page or size below 1, is empty."""
    if page < 1 or size < 1:
        return []
    first, last = page_bounds(page, size)
    return items[first:last + 1]
