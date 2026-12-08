def distinct_sums(a: int, b: int, k: int) -> list[int]:
    return sorted({i * a + (k - i) * b for i in range(k + 1)})
