def max_frequency(nums: list[int], k: int) -> int:
    total = nums.count(k)
    best_gain = 0
    for v in set(nums):
        if v == k:
            continue
        # Score +1 for each copy of v, -1 for each copy of k, and find the best run. Restart at 0 when it dips below.
        current = 0
        for i, a in enumerate(nums):
            if a == v:
                current += 1
                if current > best_gain:
                    best_gain = current
            elif a == k and current > 0:
                current -= 1
    return total + best_gain
