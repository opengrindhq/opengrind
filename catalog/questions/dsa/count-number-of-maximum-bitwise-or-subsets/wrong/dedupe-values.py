def count_max_or_subsets(nums: list[int]) -> int:
    # Wrong on purpose: equal values are treated as one value, so their positions don't count.
    ways: dict[int, int] = {}
    for x in set(nums):
        grown = dict(ways)
        for value, count in ways.items():
            grown[value | x] = grown.get(value | x, 0) + count
        grown[x] = grown.get(x, 0) + 1
        ways = grown
    return ways[max(ways)]
