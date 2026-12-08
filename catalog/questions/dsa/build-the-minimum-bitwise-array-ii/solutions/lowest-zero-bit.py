def min_bitwise_array(nums: list[int]) -> list[int]:
    ans = []
    for p in nums:
        # t is the lowest bit of p that is off. The answer clears the bit just below it.
        t = 0
        while (p >> t) & 1:
            t += 1
        ans.append(-1 if t == 0 else p ^ (1 << (t - 1)))
    return ans
