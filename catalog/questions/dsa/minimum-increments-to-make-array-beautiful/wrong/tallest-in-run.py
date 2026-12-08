def min_increment_operations(nums: list[int], k: int) -> int:
    # Wrong on purpose: each run of three that is still short of k gets its tallest entry lifted to k.
    values = nums[:]
    total = 0
    for i in range(len(values) - 2):
        window = values[i:i + 3]
        if max(window) < k:
            j = i + window.index(max(window))
            total += k - values[j]
            values[j] = k
    return total
