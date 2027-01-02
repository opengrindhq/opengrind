def distinct_sums(a: int, b: int, k: int) -> list[int]:
    sums = set()
    for count_a in range(k + 1):
        count_b = k - count_a
        total = count_a * a + count_b * b
        sums.add(total)
    return sorted(sums)
