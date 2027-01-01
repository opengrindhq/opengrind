def find_subarrays(nums):
    seen = set()
    for i in range(len(nums) - 1):
        left = nums[i]
        right = nums[i + 1]
        total = left + right
        if total in seen:
            return True
        seen.add(total)
    return False
