def nth_super_ugly_number(n: int, primes: list[int]) -> int:
    ugly = [1]
    pointer = [0] * len(primes)  # for each prime, the place in the list of the number it multiplies next
    offer = list(primes)  # for each prime, that product
    while len(ugly) < n:
        value = min(offer)
        ugly.append(value)
        # Several primes can offer the same value; each of them moves on, so the value is listed once.
        for j in range(len(primes)):
            if offer[j] == value:
                pointer[j] += 1
                offer[j] = ugly[pointer[j]] * primes[j]
    return ugly[n - 1]
