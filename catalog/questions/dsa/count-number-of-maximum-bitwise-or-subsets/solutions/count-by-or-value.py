def count_max_or_subsets(nums: list[int]) -> int:
    # ways[v] is how many non-empty subsets of the numbers so far have the OR v.
    ways: dict[int, int] = {}
    for x in nums:
        grown = dict(ways)
        for value, count in ways.items():
            merged = value | x
            grown[merged] = grown.get(merged, 0) + count
        grown[x] = grown.get(x, 0) + 1
        ways = grown
    # Taking a number never lowers an OR, so the largest key is the OR of all the numbers.
    return ways[max(ways)]
