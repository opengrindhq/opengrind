def find_longest_chain(pairs: list[list[int]]) -> int:
    ordered = sorted(pairs, key=lambda p: p[1])
    n = len(ordered)
    best = 0
    for mask in range(1, 1 << n):
        picked = [ordered[i] for i in range(n) if mask >> i & 1]
        if all(picked[k][1] < picked[k + 1][0] for k in range(len(picked) - 1)):
            best = max(best, len(picked))
    return best
