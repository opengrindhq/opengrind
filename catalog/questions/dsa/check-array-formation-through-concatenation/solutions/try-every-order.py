def orders(items):
    if len(items) <= 1:
        yield items
        return
    for i in range(len(items)):
        rest = items[:i] + items[i + 1:]
        for tail in orders(rest):
            yield [items[i]] + tail


def can_form_array(arr, pieces):
    for order in orders(pieces):
        joined = []
        for piece in order:
            joined.extend(piece)
        if joined == arr:
            return True
    return False
