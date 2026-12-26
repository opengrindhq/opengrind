def find_max_k(nums: list[int]) -> int:
    # Wrong on purpose: returns the first positive value whose opposite is in the list, not the largest.
    for x in nums:
        opposite = -x
        found = x > 0 and opposite in nums
        if found:
            return x
    return -1
