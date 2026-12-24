def min_steps(n: int) -> int:
    best = [0] * (n + 1)  # best[i]: fewest steps to show i letters
    for i in range(2, n + 1):
        pastes = i - 1  # from the single letter: copy once, then paste one letter at a time
        cost = 1 + pastes
        fewest = cost
        for d in range(2, i):
            if i % d == 0:
                pastes = i // d - 1  # from a screen of d letters
                cost = best[d] + 1 + pastes
                fewest = min(fewest, cost)
        best[i] = fewest
    return best[n]
