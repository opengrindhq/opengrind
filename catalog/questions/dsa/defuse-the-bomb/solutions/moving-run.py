def decrypt(code: list[int], k: int) -> list[int]:
    n = len(code)
    if k == 0:
        return [0] * n
    size = abs(k)
    # The first run: the k entries after position 0, or the |k| entries before it.
    start = 1 if k > 0 else n + k
    total = sum(code[(start + j) % n] for j in range(size))
    result = []
    for _ in range(n):
        result.append(total)
        # Slide the run one step: the entry at its left end leaves, and the entry after its right end joins.
        total += code[(start + size) % n] - code[start % n]
        start += 1
    return result
