def min_operations(nums: list[int], k: int) -> int:
    needed = set(range(1, k + 1))
    ops = 0
    for i in range(len(nums) - 1, -1, -1):
        value = nums[i]
        ops += 1
        needed.discard(value)  # a repeat or a value above k isn't in the set, so nothing changes
        if not needed:
            return ops
    return ops
