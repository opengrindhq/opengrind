def min_prefix_distinct_sum(nums: list[int]) -> int:
    freq = {}
    for x in nums:
        freq[x] = freq.get(x, 0) + 1
    counts = sorted(freq.values(), reverse=True)
    n = len(nums)
    total = 0
    placed = 0
    for c in counts:
        counted = n - placed
        total += counted
        placed += c
    return total
