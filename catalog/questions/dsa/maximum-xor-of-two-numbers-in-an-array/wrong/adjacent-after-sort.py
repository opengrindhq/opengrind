def find_maximum_xor(nums):
    ordered = sorted(nums)
    return max((a ^ b for a, b in zip(ordered, ordered[1:])), default=0)
