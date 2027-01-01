from itertools import combinations


def largest_set_size(first: list[int], second: list[int]) -> int:
    half = len(first) // 2
    # Every way to choose which half of each list stays.
    first_ways = list(combinations(first, half))
    second_ways = list(combinations(second, half))
    best = 0
    for kept in first_ways:
        sizes = [len(set(kept + other)) for other in second_ways]
        best = max(best, max(sizes))
    return best
