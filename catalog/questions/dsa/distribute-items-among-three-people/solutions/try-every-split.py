def count_distributions(n: int) -> int:
    count = 0
    for a in range(1, n):
        for b in range(1, n - a):
            c = n - a - b
            shares = [a, b, c]
            top = max(shares)
            holders = shares.count(top)
            if holders == 1:
                count += 1
    return count
