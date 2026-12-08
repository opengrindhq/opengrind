def racecar(target: int) -> int:
    # Reverses partway, but only after backing up zero steps.
    best = [0] * (target + 1)
    for i in range(1, target + 1):
        k = i.bit_length()
        if i == (1 << k) - 1:
            best[i] = k
            continue
        best[i] = k + 1 + best[(1 << k) - 1 - i]
        back = (1 << (k - 1)) - 1
        best[i] = min(best[i], k + 1 + best[i - back])
    return best[target]
