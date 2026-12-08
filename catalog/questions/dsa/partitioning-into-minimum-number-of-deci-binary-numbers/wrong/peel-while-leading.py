def min_partitions(n):
    # Wrong on purpose: rounds stop as soon as the leading digit is used up.
    digits = [int(c) for c in n]
    rounds = 0
    while digits[0] > 0:
        digits = [d - 1 if d > 0 else 0 for d in digits]
        rounds += 1
    return rounds
