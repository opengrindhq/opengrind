def count_special_primes(n: int) -> int:
    if n < 2:
        return 0

    # Strike out every number that a smaller prime divides.
    prime = [True] * (n + 1)
    prime[0] = prime[1] = False
    for i in range(2, int(n ** 0.5) + 1):
        if prime[i]:
            start = i * i
            prime[start::i] = [False] * len(range(start, n + 1, i))

    # Mark every sum of a square and a fourth power that fits.
    marked = [False] * (n + 1)
    a = 1
    while a * a + 1 <= n:
        square = a * a
        b = 1
        while True:
            fourth = b ** 4
            v = square + fourth
            if v > n:
                break
            marked[v] = True
            b += 1
        a += 1

    # Count the numbers that are in both lists.
    count = 0
    for p in range(2, n + 1):
        if prime[p] and marked[p]:
            count += 1
    return count
