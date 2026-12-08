def min_bitwise_array(nums: list[int]) -> list[int]:
    ans = []
    for p in nums:
        # Every even prime (only 2 is prime and even) has no partner.
        if p % 2 == 0:
            ans.append(-1)
            continue
        # The first zero bit of the prime sits just above its run of ones at the end.
        bit = 1
        while p & bit:
            bit <<= 1
        ans.append(p - (bit >> 1))
    return ans
