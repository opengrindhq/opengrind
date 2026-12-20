def hamming_weight(n: int) -> int:
    count = 0
    while n:
        count += 1
        below = n - 1
        rest = n & below
        n = rest
    return count
