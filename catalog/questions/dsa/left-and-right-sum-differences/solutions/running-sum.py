def left_right_difference(nums: list[int]) -> list[int]:
    total = sum(nums)
    left_sum = 0
    ans = []
    for x in nums:
        right_sum = total - left_sum - x
        ans.append(abs(left_sum - right_sum))
        left_sum += x
    return ans
