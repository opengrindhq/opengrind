def left_right_difference(nums: list[int]) -> list[int]:
    total = sum(nums)
    left_sum = 0
    ans = []
    for i, x in enumerate(nums):
        # The right sum is what remains of the total without the left sum and this number.
        right_sum = total - left_sum - x
        difference = abs(left_sum - right_sum)
        ans.append(difference)
        left_sum += x
    return ans
