def smallest_k_distinct_window(values, k):
    best = None
    n = len(values)
    for left in range(n):
        seen = set()
        for right in range(left, n):
            seen.add(values[right])
            if len(seen) == k:
                if best is None or right - left < best[1] - best[0]:
                    best = (left, right)
                break
    return list(best) if best else [-1, -1]
