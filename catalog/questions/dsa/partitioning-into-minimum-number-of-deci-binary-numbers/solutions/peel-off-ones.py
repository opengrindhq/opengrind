def min_partitions(n):
    digits = [int(c) for c in n]
    rounds = 0
    while any(digits):
        digits = [d - 1 if d > 0 else 0 for d in digits]
        rounds += 1
    return rounds
