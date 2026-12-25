def max_average(nums: list[int], k: int) -> float:
    n = len(nums)

    def reaches(guess: float) -> bool:
        # Shift every entry down by the guess. A run whose average is at least the guess has a sum of at
        # least zero after the shift, so look for a run of at least k entries with a non-negative sum.
        prefix = [0.0] * (n + 1)
        for i in range(n):
            prefix[i + 1] = prefix[i] + nums[i] - guess
        lowest = float("inf")
        for i in range(k, n + 1):
            lowest = min(lowest, prefix[i - k])
            total = prefix[i] - lowest
            if total >= 0:
                return True
        return False

    lo, hi = float(min(nums)), float(max(nums))
    for _ in range(60):
        mid = (lo + hi) / 2
        if reaches(mid):
            lo = mid
        else:
            hi = mid
    return lo
