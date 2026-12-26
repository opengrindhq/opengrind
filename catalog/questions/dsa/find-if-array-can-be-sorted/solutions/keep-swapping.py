def can_sort_array(nums: list[int]) -> bool:
    nums = list(nums)
    changed = True
    while changed:
        changed = False
        for i in range(len(nums) - 1):
            left, right = nums[i], nums[i + 1]
            left_bits, right_bits = bin(left).count("1"), bin(right).count("1")
            if left > right and left_bits == right_bits:
                nums[i], nums[i + 1] = right, left
                changed = True
    return all(nums[i] <= nums[i + 1] for i in range(len(nums) - 1))
