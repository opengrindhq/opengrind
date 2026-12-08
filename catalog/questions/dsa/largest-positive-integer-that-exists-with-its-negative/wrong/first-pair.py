def find_max_k(nums: list[int]) -> int:
    # Wrong on purpose: returns the first positive value that has its negative, not the largest.
    for x in nums:
        if x > 0 and -x in nums:
            return x
    return -1
