def min_prefix_distinct_sum(nums: list[int]) -> int:
    # Wrong on purpose: open the smallest groups first.
    freq = {}
    for x in nums:
        freq[x] = freq.get(x, 0) + 1
    counts = sorted(freq.values())
    n = len(nums)
    total = 0
    placed = 0
    for c in counts:
        total += n - placed
        placed += c
    return total
