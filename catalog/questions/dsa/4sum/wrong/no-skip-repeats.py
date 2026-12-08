def four_sum(nums: list[int], target: int) -> list[list[int]]:
    # Wrong on purpose: the sorted search, but repeated values are never skipped.
    nums = sorted(nums)
    n = len(nums)
    result = []
    for i in range(n - 3):
        for j in range(i + 1, n - 2):
            left, right = j + 1, n - 1
            while left < right:
                total = nums[i] + nums[j] + nums[left] + nums[right]
                if total < target:
                    left += 1
                elif total > target:
                    right -= 1
                else:
                    result.append([nums[i], nums[j], nums[left], nums[right]])
                    left += 1
                    right -= 1
    return result
