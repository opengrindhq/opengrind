from bisect import bisect_right


def sum_at_most(arr: list[int], queries: list[int]) -> list[int]:
    # Wrong on purpose: answers the queries in sorted order and returns them that way.
    values = sorted(arr)
    prefix = [0]
    for v in values:
        prefix.append(prefix[-1] + v)
    out = []
    for q in sorted(queries):
        out.append(prefix[bisect_right(values, q)])
    return out
