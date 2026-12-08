def is_array_special(nums: list[int]) -> bool:
    for i in range(1, len(nums)):
        # Two whole numbers have different parity exactly when their sum is odd.
        if (nums[i - 1] + nums[i]) % 2 == 0:
            return False
    return True
