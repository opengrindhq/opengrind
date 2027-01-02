def max_circular_sum(nums: list[int]) -> int:
    n = len(nums)
    best = 0
    for mask in range(1 << n):
        total = 0
        touching = 0  # chosen neighbours around the circle: one run of two gives 1, a run of three gives 2 or more
        for i in range(n):
            if mask >> i & 1:
                total += nums[i]
                if mask >> ((i + 1) % n) & 1:
                    touching += 1
        if touching <= 1:
            best = max(best, total)
    return best
