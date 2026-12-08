def find_unpaired(nums: list[int], k: int) -> int:
    # Wrong on purpose: the partner is taken as x + k instead of x XOR k.
    present = set(nums)
    for x in nums:
        if x + k not in present:
            return x
    return -1
