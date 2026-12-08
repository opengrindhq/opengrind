def count_max_or_subsets(nums: list[int]) -> int:
    # ways[v] is how many non-empty subsets seen so far have bitwise OR v.
    ways: dict[int, int] = {}
    for x in nums:
        grown = dict(ways)
        for value, count in ways.items():
            grown[value | x] = grown.get(value | x, 0) + count
        grown[x] = grown.get(x, 0) + 1
        ways = grown
    # Adding a number never lowers an OR, so the largest key is the OR of every number.
    return ways[max(ways)]
