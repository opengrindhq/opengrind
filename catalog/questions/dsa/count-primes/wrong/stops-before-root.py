def count_primes(n):
    # Wrong on purpose: the walk leaves out the whole number at the rounded-down square root.
    if n < 3:
        return 0
    is_prime = [True] * n
    is_prime[0] = is_prime[1] = False
    root = int(n ** 0.5)
    for i in range(2, root):
        if is_prime[i]:
            # A multiple between i and i * i has a smaller prime factor, so it is already gone.
            square = i * i
            is_prime[square::i] = [False] * len(range(square, n, i))
    count = sum(is_prime)
    return count
