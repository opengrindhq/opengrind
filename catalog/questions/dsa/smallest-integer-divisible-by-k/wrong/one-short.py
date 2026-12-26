def smallest_repunit_div_by_k(k: int) -> int:
    last = k - 1
    rest = 0
    for length in range(1, last + 1):
        total = rest * 10 + 1
        rest = total % k
        if rest == 0:
            return length
    return -1
