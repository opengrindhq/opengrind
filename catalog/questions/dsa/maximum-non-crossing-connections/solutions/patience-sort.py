import bisect


def max_connections(a: list[int], b: list[int]) -> int:
    order = sorted(range(len(a)), key=lambda i: a[i])
    tails: list[int] = []
    for i in order:
        pos = bisect.bisect_left(tails, b[i])
        if pos == len(tails):
            tails.append(b[i])
        else:
            tails[pos] = b[i]
    return len(tails)
