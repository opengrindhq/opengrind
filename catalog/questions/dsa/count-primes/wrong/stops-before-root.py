def count_primes(n):
    # Wrong on purpose: the walk leaves out the whole number at the rounded-down square root.
    if n < 3:
        return 0
    is_prime = bytearray([1]) * n
    is_prime[0] = is_prime[1] = 0
    for i in range(2, int(n ** 0.5)):
        if is_prime[i]:
            is_prime[i * i::i] = bytearray(len(range(i * i, n, i)))
    return sum(is_prime)
