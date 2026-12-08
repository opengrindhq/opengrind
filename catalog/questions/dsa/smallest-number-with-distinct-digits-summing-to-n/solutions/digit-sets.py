def smallest_number_with_digit_sum(n: int) -> int:
    best = -1
    for mask in range(1, 512):
        total = 0
        value = 0
        for d in range(1, 10):
            if (mask >> (d - 1)) & 1:
                total += d
                value = value * 10 + d
        if total == n and (best == -1 or value < best):
            best = value
    return best
