def smallest_repunit_div_by_k(k: int) -> int:
    # Only what is left over after dividing by k is kept, never the repunit itself.
    rest = 0
    for length in range(1, k + 1):
        total = rest * 10 + 1
        rest = total % k
        if rest == 0:
            return length
    return -1
