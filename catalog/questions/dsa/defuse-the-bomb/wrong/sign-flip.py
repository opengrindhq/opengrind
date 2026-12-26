def decrypt(code: list[int], k: int) -> list[int]:
    # Wrong on purpose: a negative key adds up the numbers after each position instead of before it.
    n = len(code)
    if k == 0:
        return [0] * n
    size = abs(k)
    result = []
    for i in range(n):
        result.append(sum(code[(i + j) % n] for j in range(1, size + 1)))
    return result
