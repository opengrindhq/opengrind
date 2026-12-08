def largest_sum_of_averages(nums: list[int], k: int) -> float:
    # Wrong on purpose: cuts the list into k groups of nearly equal length, whatever the values.
    n = len(nums)
    base, extra = divmod(n, k)
    total = 0.0
    start = 0
    for g in range(k):
        size = base + (1 if g < extra else 0)
        part = nums[start : start + size]
        total += sum(part) / len(part)
        start += size
    return total
