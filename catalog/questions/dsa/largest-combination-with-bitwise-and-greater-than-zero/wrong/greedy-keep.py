def largest_combination(candidates):
    # Wrong on purpose: takes each candidate in order whenever the running AND stays above 0.
    acc = -1
    count = 0
    for x in candidates:
        if acc & x > 0:
            acc &= x
            count += 1
    return count
