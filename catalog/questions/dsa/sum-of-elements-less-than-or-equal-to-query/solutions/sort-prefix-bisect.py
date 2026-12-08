from bisect import bisect_right


def sum_at_most(arr: list[int], queries: list[int]) -> list[int]:
    values = sorted(arr)
    prefix = [0]
    for v in values:
        prefix.append(prefix[-1] + v)
    return [prefix[bisect_right(values, q)] for q in queries]
