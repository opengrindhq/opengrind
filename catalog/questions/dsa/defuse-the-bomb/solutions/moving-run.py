def decrypt(code: list[int], k: int) -> list[int]:
    n = len(code)
    if k == 0:
        return [0] * n
    size = abs(k)
    # The first run: the k numbers after position 0, or the |k| numbers before it.
    start = 1 if k > 0 else n + k
    total = sum(code[(start + j) % n] for j in range(size))
    result = []
    for i in range(n):
        first = start % n
        last = (start + size - 1) % n
        result.append(total)
        # Move the run one position: the number after its last one joins, and its first one leaves.
        joins = code[(last + 1) % n]
        leaves = code[first]
        total += joins - leaves
        start += 1
    return result
