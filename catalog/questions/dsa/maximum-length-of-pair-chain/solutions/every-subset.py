def find_longest_chain(pairs: list[list[int]]) -> int:
    ordered = sorted(pairs, key=lambda p: p[1])
    n = len(ordered)
    best = 0
    # Each mask from 1 to 2^n - 1 names one set: bit i says whether ordered[i] is in it.
    for mask in range(1, 1 << n):
        picked = [ordered[i] for i in range(n) if mask >> i & 1]
        size = len(picked)
        is_chain = all(picked[k][1] < picked[k + 1][0] for k in range(size - 1))
        if is_chain:
            best = max(best, size)
    return best
