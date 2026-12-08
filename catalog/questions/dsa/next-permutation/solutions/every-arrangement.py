def arrangements(items):
    if len(items) <= 1:
        yield list(items)
        return
    for k in range(len(items)):
        rest = items[:k] + items[k + 1:]
        for tail in arrangements(rest):
            yield [items[k]] + tail


def next_permutation(nums):
    current = list(nums)
    best = None
    for arrangement in arrangements(current):
        if arrangement > current and (best is None or arrangement < best):
            best = arrangement
    nums[:] = best if best is not None else sorted(current)
