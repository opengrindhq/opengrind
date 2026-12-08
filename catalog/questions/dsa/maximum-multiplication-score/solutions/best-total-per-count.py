def max_score(a: list[int], b: list[int]) -> int:
    best = [0, None, None, None, None]  # best[k]: best total matching the first k weights so far
    for y in b:
        for k in range(4, 0, -1):
            if best[k - 1] is not None:
                cand = best[k - 1] + a[k - 1] * y
                if best[k] is None or cand > best[k]:
                    best[k] = cand
    return best[4]
