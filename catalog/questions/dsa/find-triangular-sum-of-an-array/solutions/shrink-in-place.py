def triangular_sum(nums: list) -> int:
    length = len(nums)
    while length > 1:
        # Left to right: nums[i + 1] is still the old value when nums[i] is written.
        for i in range(length - 1):
            left = nums[i]
            right = nums[i + 1]
            total = left + right
            digit = total % 10
            nums[i] = digit
        length -= 1
    return nums[0]
