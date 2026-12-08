import bisect


def max_connections(a: list[int], b: list[int]) -> int:
    # Wrong on purpose: ignores the top ends and reads the bottom ends in the given order.
    tails: list[int] = []
    for x in b:
        pos = bisect.bisect_left(tails, x)
        if pos == len(tails):
            tails.append(x)
        else:
            tails[pos] = x
    return len(tails)
