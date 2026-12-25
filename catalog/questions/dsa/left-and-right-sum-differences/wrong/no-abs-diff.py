def left_right_difference(nums: list[int]) -> list[int]:
    total = sum(nums)
    left_sum = 0
    ans = []
    for i, x in enumerate(nums):
        right_sum = total - left_sum - x
        # The slip: this is negative wherever the right sum is bigger.
        difference = left_sum - right_sum
        ans.append(difference)
        left_sum += x
    return ans
