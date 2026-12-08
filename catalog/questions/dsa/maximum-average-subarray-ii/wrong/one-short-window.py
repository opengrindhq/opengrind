def max_average(nums: list[int], k: int) -> float:
    # Wrong on purpose: the yes-or-no check accepts runs one entry shorter than k.
    n = len(nums)

    def reaches(guess: float) -> bool:
        prefix = [0.0] * (n + 1)
        for i in range(n):
            prefix[i + 1] = prefix[i] + nums[i] - guess
        lowest = float("inf")
        for i in range(k - 1, n + 1):
            lowest = min(lowest, prefix[i - k + 1])
            if prefix[i] - lowest >= 0:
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
