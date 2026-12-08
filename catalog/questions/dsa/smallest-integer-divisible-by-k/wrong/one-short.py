def smallest_repunit_div_by_k(k: int) -> int:
    rest = 0
    for length in range(1, k):
        rest = (rest * 10 + 1) % k
        if rest == 0:
            return length
    return -1
