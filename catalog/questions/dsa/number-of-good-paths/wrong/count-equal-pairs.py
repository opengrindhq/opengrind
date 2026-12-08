from collections import Counter


def number_of_good_paths(vals: list[int], edges: list[list[int]]) -> int:
    # Wrong on purpose: counts every pair of equal values as a good path, without checking the path between them.
    total = len(vals)
    for count in Counter(vals).values():
        total += count * (count - 1) // 2
    return total
