def count_equal_pairs(code: list[int], k: int) -> int:
    total = 0
    n = len(code)
    for i in range(n - 1):
        for j in range(i + 1, min(n, i + k + 1)):
            if code[i] == code[j]:
                total += 1
    return total
