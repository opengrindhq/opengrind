def four_sum(nums: list[int], target: int) -> list[list[int]]:
    # Wrong on purpose: prunes the outer loop once a value passes the target, as if all values were positive.
    nums = sorted(nums)
    n = len(nums)
    result = []
    for i in range(n - 3):
        if nums[i] > target:
            break
        for j in range(i + 1, n - 2):
            if j > i + 1 and nums[j] == nums[j - 1]:
                continue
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
                    while left < right and nums[left] == nums[left - 1]:
                        left += 1
                    while left < right and nums[right] == nums[right + 1]:
                        right -= 1
    return result
