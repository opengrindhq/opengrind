def count_excellent_pairs(nums: list[int], k: int) -> int:
    distinct = set(nums)
    # Numbers up to 10^9 have at most 29 one bits (the array leaves room for 30).
    counts = [0] * 31
    for value in distinct:
        ones = bin(value).count("1")
        counts[ones] += 1
    # Only the groups that hold a value can make a pair.
    groups = [ones for ones in range(31) if counts[ones] > 0]
    total = 0
    for a in groups:
        for b in groups:
            # The OR and AND of two values together carry the same 1 bits as the two values themselves.
            score = a + b
            pairs = counts[a] * counts[b]
            if score >= k:
                total += pairs
    return total
