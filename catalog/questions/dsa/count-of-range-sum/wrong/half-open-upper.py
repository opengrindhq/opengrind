def count_range_sum(nums: list[int], lower: int, upper: int) -> int:
    # Wrong on purpose: the upper bound is treated as exclusive, so a stretch totalling exactly upper is dropped.
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)
    total = 0
    for i in range(len(prefix)):
        for j in range(i + 1, len(prefix)):
            if lower <= prefix[j] - prefix[i] < upper:
                total += 1
    return total
