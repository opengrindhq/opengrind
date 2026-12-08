def rob(nums: list[int]) -> int:
    # Wrong on purpose: only the even-numbered shops or only the odd-numbered shops are robbed.
    return max(sum(nums[0::2]), sum(nums[1::2]))
