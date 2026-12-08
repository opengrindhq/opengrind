def distinct_sums(a: int, b: int, k: int) -> list[int]:
    # Wrong on purpose: the loop stops one short, so the all-A choice is never tried.
    return sorted({i * a + (k - i) * b for i in range(k)})
