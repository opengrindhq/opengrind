def min_reachable(a: int, b: int) -> int:
    if b <= 0:
        # The operation adds |b| to a, so a never goes below its start.
        return a
    smallest = a
    before = -1  # a's value one operation ago; -1 is never a real value
    while True:
        after = abs(a - b)
        smallest = min(smallest, after)
        if after == before:
            # Back where we were one operation ago: only these two values from now on.
            return smallest
        before, a = a, after
