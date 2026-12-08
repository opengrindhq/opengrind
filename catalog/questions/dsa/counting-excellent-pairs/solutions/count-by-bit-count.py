def count_excellent_pairs(nums: list[int], k: int) -> int:
    distinct = set(nums)
    # Numbers up to 10^9 have at most 29 one bits (the array leaves room for 30).
    counts = [0] * 31
    for value in distinct:
        counts[bin(value).count("1")] += 1
    total = 0
    for a in range(31):
        for b in range(31):
            # The OR and AND of two values together carry the same 1 bits as the two values themselves.
            if a + b >= k:
                total += counts[a] * counts[b]
    return total
