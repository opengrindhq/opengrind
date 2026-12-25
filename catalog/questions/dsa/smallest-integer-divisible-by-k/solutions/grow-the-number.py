def smallest_repunit_div_by_k(k: int) -> int:
    n = 0
    for length in range(1, k + 1):
        n = n * 10 + 1
        rest = n % k
        if rest == 0:
            return length
    return -1
