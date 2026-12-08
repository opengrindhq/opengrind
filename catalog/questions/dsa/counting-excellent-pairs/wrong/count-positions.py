def count_excellent_pairs(nums: list[int], k: int) -> int:
    # Wrong on purpose: counts every copy of a value in nums, not each distinct value once.
    counts = [0] * 31
    for value in nums:
        counts[bin(value).count("1")] += 1
    total = 0
    for a in range(31):
        for b in range(31):
            if a + b >= k:
                total += counts[a] * counts[b]
    return total
