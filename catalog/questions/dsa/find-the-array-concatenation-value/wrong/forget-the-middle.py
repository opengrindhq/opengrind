def find_the_array_conc_val(nums: list[int]) -> int:
    # Wrong on purpose: never adds the number left alone in the middle of an odd-length array.
    total = 0
    left, right = 0, len(nums) - 1
    while left < right:
        total += int(str(nums[left]) + str(nums[right]))
        left += 1
        right -= 1
    return total
