def valid_subarray_size(nums: list[int], threshold: int) -> int:
    best = -1
    n = len(nums)
    for i in range(n):
        smallest = nums[i]
        for j in range(i, n):
            smallest = min(smallest, nums[j])
            size = j - i + 1
            product = smallest * size
            if product > threshold:
                best = max(best, size)
    return best
