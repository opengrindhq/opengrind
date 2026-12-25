def count_megaprimes(queries):
    # Wrong on purpose: subtracts the total at the left end, which counts the left end itself.
    limit = 8000
    is_prime = [True] * (limit + 1)
    is_prime[0] = False
    is_prime[1] = False
    for p in range(2, 90):
        if is_prime[p]:
            for m in range(p * p, limit + 1, p):
                is_prime[m] = False
    prefix = [0] * (limit + 1)
    for n in range(1, limit + 1):
        good = is_prime[n] and all(c in '2357' for c in str(n))
        prefix[n] = prefix[n - 1] + (1 if good else 0)
    return [prefix[right] - prefix[left] for left, right in queries]
