def max_connections(a: list[int], b: list[int]) -> int:
    order = sorted(range(len(a)), key=lambda i: a[i])
    seq = [b[i] for i in order]
    best = [1] * len(seq)
    for j in range(len(seq)):
        for i in range(j):
            if seq[i] < seq[j] and best[i] + 1 > best[j]:
                best[j] = best[i] + 1
    return max(best)
