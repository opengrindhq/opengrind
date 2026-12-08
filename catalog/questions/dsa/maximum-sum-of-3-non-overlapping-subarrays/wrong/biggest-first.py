def max_sum_of_three_subarrays(nums: list[int], k: int) -> list[int]:
    # Wrong on purpose: takes the biggest window, then the biggest one that does not overlap it, and so on.
    n = len(nums)
    sums = [sum(nums[i:i + k]) for i in range(n - k + 1)]
    blocked = [False] * len(sums)
    chosen = []
    for _ in range(3):
        best = -1
        for i in range(len(sums)):
            if not blocked[i] and (best == -1 or sums[i] > sums[best]):
                best = i
        chosen.append(best)
        for j in range(max(0, best - k + 1), min(len(sums), best + k)):
            blocked[j] = True
    return sorted(chosen)
