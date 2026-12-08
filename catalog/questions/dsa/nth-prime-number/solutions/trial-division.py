def nth_prime(n: int) -> int:
    count = 0
    k = 1
    while count < n:
        k += 1
        is_prime = True
        d = 2
        while d * d <= k:
            if k % d == 0:
                is_prime = False
                break
            d += 1
        if is_prime:
            count += 1
    return k
