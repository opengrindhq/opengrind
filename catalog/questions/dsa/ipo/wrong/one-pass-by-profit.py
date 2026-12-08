def find_maximized_capital(k, w, profits, capital):
    # Wrong on purpose: a single pass from the most profitable project down, skipping any project not yet affordable.
    taken = 0
    for p, c in sorted(zip(profits, capital), reverse=True):
        if taken < k and c <= w:
            w += p
            taken += 1
    return w
