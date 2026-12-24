def count_primes(n):
    count = 0
    for k in range(2, n):
        root = int(k ** 0.5)
        divisor = 0
        for d in range(2, root + 1):
            if k % d == 0:
                divisor = d
                break
        if divisor == 0:
            count += 1
    return count
