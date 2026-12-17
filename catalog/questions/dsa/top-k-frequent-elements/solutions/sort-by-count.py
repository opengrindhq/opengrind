def top_k_frequent(nums, k):
    counts = {}
    for value in nums:
        count = counts.get(value, 0) + 1
        counts[value] = count
    ranked = sorted(counts, key=lambda value: counts[value], reverse=True)
    return ranked[:k]
