def min_operations(nums: list[int], k: int) -> int:
    collected = []
    ops = 0
    for i in range(len(nums) - 1, -1, -1):
        collected.append(nums[i])
        ops += 1
        # Start over: look through the whole collection for every value from 1 to k.
        missing = []
        for wanted in range(1, k + 1):
            if wanted not in collected:
                missing.append(wanted)
        if not missing:
            return ops
    return ops
