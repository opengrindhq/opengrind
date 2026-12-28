from math import gcd


def is_good_array(nums: list[int]) -> bool:
    # Wrong on purpose: good only when some single pair of numbers has no common factor.
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            shared = gcd(nums[i], nums[j])
            if shared == 1:
                return True
    return len(nums) == 1 and nums[0] == 1
