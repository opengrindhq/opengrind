def min_operations(nums: list[int], k: int) -> int:
    needed = set(range(1, k + 1))
    ops = 0
    for x in reversed(nums):
        ops += 1
        needed.discard(x)
        if not needed:
            return ops
    return ops
