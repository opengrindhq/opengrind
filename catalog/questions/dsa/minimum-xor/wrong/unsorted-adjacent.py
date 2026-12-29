def min_xor(nums: list[int]) -> int:
    # Wrong on purpose: compares neighbours in input order, without sorting.
    best = None
    for i in range(len(nums) - 1):
        low = nums[i]
        high = nums[i + 1]
        value = low ^ high
        if best is None or value < best:
            best = value
    return best
