def longest_span(a1: list[int], a2: list[int]) -> int:
    best = 0
    for start in range(len(a1)):
        sum1 = sum2 = 0
        for end in range(start, len(a1)):
            sum1 += a1[end]
            sum2 += a2[end]
            if sum1 == sum2:
                length = end - start + 1
                best = max(best, length)
    return best
