def smallest_repunit_div_by_k(k: int) -> int:
    # Keeps the repunit in an unsigned 64-bit integer, as if it always fit.
    n = 0
    for length in range(1, k + 1):
        n = (n * 10 + 1) % 2 ** 64
        if n % k == 0:
            return length
    return -1
