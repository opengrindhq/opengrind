def maximum_score(a: int, b: int, c: int) -> int:
    total = a + b + c
    biggest = max(a, b, c)
    return min(total // 2, total - biggest)
