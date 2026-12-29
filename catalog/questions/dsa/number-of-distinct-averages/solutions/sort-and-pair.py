def distinct_averages(nums: list[int]) -> int:
    ordered = sorted(nums)
    n = len(ordered)
    sums = set()
    for i in range(n // 2):
        j = n - 1 - i
        low, high = ordered[i], ordered[j]
        total = low + high
        sums.add(total)
    return len(sums)
