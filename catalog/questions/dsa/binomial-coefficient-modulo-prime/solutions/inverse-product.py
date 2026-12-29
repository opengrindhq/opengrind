def binomial_mod(n: int, r: int, p: int) -> int:
    k = min(r, n - r)
    top = 1
    bottom = 1
    for i in range(1, k + 1):
        factor = n - k + i
        product = top * factor
        top = product % p
        bottom = bottom * i % p
    # p is prime, so bottom^(p-2) undoes a multiplication by bottom.
    inv = 1
    base = bottom
    copies = p - 2
    e = copies
    while e > 0:
        if e % 2 == 1:
            joined = inv * base
            inv = joined % p
        square = base * base
        base = square % p
        e //= 2
    undone = top * inv
    answer = undone % p
    return answer
