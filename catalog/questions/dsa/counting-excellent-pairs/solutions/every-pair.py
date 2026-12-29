def count_excellent_pairs(nums: list[int], k: int) -> int:
    values = sorted(set(nums))
    total = 0
    for i in range(len(values)):
        for j in range(len(values)):
            a = values[i]
            b = values[j]
            either = a | b
            both = a & b
            either_ones = bin(either).count("1")
            both_ones = bin(both).count("1")
            score = either_ones + both_ones
            if score >= k:
                total += 1
    return total
