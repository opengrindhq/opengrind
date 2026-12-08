def second_most_frequent(nums: list[int]) -> int:
    counts = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    ranked = sorted(counts, key=lambda x: (-counts[x], x))
    return ranked[1]
