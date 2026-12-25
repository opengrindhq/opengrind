def max_average(nums: list[int], k: int) -> float:
    # Try every run of at least k entries, using running totals for each sum.
    n = len(nums)
    prefix = [0] * (n + 1)
    for i in range(n):
        prefix[i + 1] = prefix[i] + nums[i]
    best = None
    for start in range(n):
        for end in range(start + k, n + 1):
            total = prefix[end] - prefix[start]
            length = end - start
            average = total / length
            if best is None or average > best:
                best = average
    return best
