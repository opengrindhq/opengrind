def smallest_repunit_div_by_k(k: int) -> int:
    # Only the value modulo k matters: the next repunit is this one times 10 plus 1.
    rest = 0
    for length in range(1, k + 1):
        rest = (rest * 10 + 1) % k
        if rest == 0:
            return length
    return -1
