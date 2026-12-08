def sort_array_by_parity(nums: list[int]) -> list[int]:
    left, right = 0, len(nums) - 1
    while left < right:
        if nums[left] % 2 == 0:
            left += 1
        elif nums[right] % 2 == 1:
            right -= 1
        else:
            # An odd value on the left and an even one on the right are both in the wrong place.
            nums[left], nums[right] = nums[right], nums[left]
            left += 1
            right -= 1
    return nums
