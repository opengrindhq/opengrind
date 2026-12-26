def consecutive_numbers_sum(n: int) -> int:
    # Try every starting number, adding consecutive numbers until the sum reaches n.
    count = 0
    for start in range(1, n + 1):
        total, term = 0, start
        while total < n:
            total += term
            term += 1
        if total == n:
            count += 1
    return count
