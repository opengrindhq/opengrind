def min_bitwise_array(nums: list[int]) -> list[int]:
    # Wrong on purpose: clears the lowest one bit of the prime instead of the top bit of the run of ones.
    ans = []
    for p in nums:
        ans.append(-1 if p == 2 else p ^ 1)
    return ans
