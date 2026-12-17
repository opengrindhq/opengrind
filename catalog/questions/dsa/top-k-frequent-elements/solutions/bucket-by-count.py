def top_k_frequent(nums, k):
    counts = {}
    for value in nums:
        count = counts.get(value, 0) + 1
        counts[value] = count
    buckets = [[] for _ in range(len(nums) + 1)]
    for value, count in counts.items():
        buckets[count].append(value)
    result = []
    for count in range(len(nums), 0, -1):
        for value in buckets[count]:
            if len(result) == k:
                return result
            result.append(value)
    return result
