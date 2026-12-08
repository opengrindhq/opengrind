def smallest_k_distinct_window(values, k):
    # Wrong on purpose: returns the first part that holds k distinct values, without shortening it.
    counts = {}
    left = 0
    for right, x in enumerate(values):
        counts[x] = counts.get(x, 0) + 1
        while len(counts) > k:
            y = values[left]
            counts[y] -= 1
            if counts[y] == 0:
                del counts[y]
            left += 1
        if len(counts) == k:
            return [left, right]
    return [-1, -1]
