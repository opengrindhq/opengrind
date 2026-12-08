from bisect import bisect_left


def sum_at_most(arr: list[int], queries: list[int]) -> list[int]:
    # Wrong on purpose: counts only values strictly less than the query.
    values = sorted(arr)
    prefix = [0]
    for v in values:
        prefix.append(prefix[-1] + v)
    return [prefix[bisect_left(values, q)] for q in queries]
