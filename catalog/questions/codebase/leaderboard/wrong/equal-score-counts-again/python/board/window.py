"""The stretches of the board the game shows: the top, and the players around one player."""


def first(order, k):
    """The first k entries of order as text, or all of them when there are fewer."""
    if k <= 0:
        return []
    return [entry.show() for entry in order[:k]]


def around(order, index, distance):
    """The entries from `distance` places above index to `distance` places below it, cut at the ends."""
    if distance < 0:
        return []
    start = max(0, index - distance)
    return [entry.show() for entry in order[start:index + distance + 1]]


def page(order, number, size):
    """Page `number` of the board, counting from 1, `size` entries to a page; [] past the end."""
    if number < 1 or size < 1:
        return []
    start = (number - 1) * size
    return [entry.show() for entry in order[start:start + size]]
