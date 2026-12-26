def is_array_special(nums: list[int]) -> bool:
    for i in range(1, len(nums)):
        # The sum of two numbers is odd exactly when one is even and the other is odd.
        if (nums[i - 1] + nums[i]) % 2 == 0:
            return False
    return True
