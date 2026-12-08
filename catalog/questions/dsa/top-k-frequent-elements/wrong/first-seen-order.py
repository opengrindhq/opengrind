def top_k_frequent(nums, k):
    # Wrong on purpose: the first k distinct values in order of appearance; counts are ignored.
    seen = []
    for value in nums:
        if value not in seen:
            seen.append(value)
    return seen[:k]
