def top_k_frequent(nums, k):
    # Wrong on purpose: the k largest distinct values are returned, not the most frequent ones.
    return sorted(set(nums), reverse=True)[:k]
