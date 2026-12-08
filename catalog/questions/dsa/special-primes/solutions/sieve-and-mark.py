def count_special_primes(n: int) -> int:
    if n < 2:
        return 0
    prime = bytearray([1]) * (n + 1)
    prime[0] = prime[1] = 0
    for i in range(2, int(n ** 0.5) + 1):
        if prime[i]:
            prime[i * i::i] = bytes(len(range(i * i, n + 1, i)))
    rep = bytearray(n + 1)
    a = 1
    while a * a + 1 <= n:
        b = 1
        while True:
            v = a * a + b ** 4
            if v > n:
                break
            rep[v] = 1
            b += 1
        a += 1
    return sum(1 for p in range(2, n + 1) if prime[p] and rep[p])
