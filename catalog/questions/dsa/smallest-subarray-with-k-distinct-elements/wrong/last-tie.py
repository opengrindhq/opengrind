def smallest_k_distinct_window(values, k):
    # Wrong on purpose: when two parts are equally short, the later one replaces the earlier one.
    counts = {}
    left = 0
    best = None
    for right, x in enumerate(values):
        counts[x] = counts.get(x, 0) + 1
        while len(counts) > k:
            y = values[left]
            counts[y] -= 1
            if counts[y] == 0:
                del counts[y]
            left += 1
        if len(counts) == k:
            while counts[values[left]] > 1:
                counts[values[left]] -= 1
                left += 1
            length = right - left + 1
            if best is None or length <= best[1] - best[0] + 1:
                best = (left, right)
    return list(best) if best else [-1, -1]
