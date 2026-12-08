def largest_combination(candidates):
    # Wrong on purpose: only looks at bits 0 to 19.
    best = 0
    for bit in range(20):
        count = 0
        for x in candidates:
            if (x >> bit) & 1:
                count += 1
        best = max(best, count)
    return best
