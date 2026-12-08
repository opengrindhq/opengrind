"""The order the search box shows matching words in."""
from collections import namedtuple

MAX_SUGGESTIONS = 10  # the box has room for ten lines

Match = namedtuple("Match", "word count")


def ranked(matches):
    """The matches in the box's order: the most searched first."""
    return sorted(matches, key=lambda m: (m.count, m.word), reverse=True)


def best(matches, k):
    """The words of the first k matches in the box's order, at most MAX_SUGGESTIONS of them."""
    if k <= 0:
        return []
    k = min(k, MAX_SUGGESTIONS)
    return [match.word for match in ranked(matches)[:k]]
