def get_subarray_beauty(nums, k, x):
    # Wrong on purpose: a negative value that repeats in the run is only counted once.
    beauties = []
    for start in range(len(nums) - k + 1):
        negatives = sorted({value for value in nums[start:start + k] if value < 0})
        beauties.append(negatives[x - 1] if len(negatives) >= x else 0)
    return beauties
