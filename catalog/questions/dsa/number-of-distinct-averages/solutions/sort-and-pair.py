def distinct_averages(nums: list[int]) -> int:
    ordered = sorted(nums)
    n = len(ordered)
    sums = set()
    for i in range(n // 2):
        sums.add(ordered[i] + ordered[n - 1 - i])
    return len(sums)
