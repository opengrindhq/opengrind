def max_kelements(nums, k):
    # Wrong on purpose: adds the k largest starting values and never puts a reduced value back.
    return sum(sorted(nums, reverse=True)[:k])
