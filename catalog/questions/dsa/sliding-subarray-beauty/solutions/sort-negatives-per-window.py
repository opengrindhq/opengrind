def get_subarray_beauty(nums, k, x):
    beauties = []
    for start in range(len(nums) - k + 1):
        negatives = sorted(value for value in nums[start:start + k] if value < 0)
        count = len(negatives)
        beauty = negatives[x - 1] if count >= x else 0
        beauties.append(beauty)
    return beauties
