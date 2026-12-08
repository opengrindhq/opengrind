def racecar(target: int) -> int:
    # Only ever overshoots, reverses once, and comes back. Never reverses before the overshoot point.
    best = [0] * (target + 1)
    for i in range(1, target + 1):
        k = i.bit_length()
        if i == (1 << k) - 1:
            best[i] = k
        else:
            best[i] = k + 1 + best[(1 << k) - 1 - i]
    return best[target]
