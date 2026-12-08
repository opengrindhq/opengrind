def racecar(target: int) -> int:
    best = [0] * (target + 1)
    for i in range(1, target + 1):
        k = i.bit_length()
        if i == (1 << k) - 1:
            best[i] = k
            continue
        # Overshoot to 2^k - 1, reverse, and come back.
        best[i] = k + 1 + best[(1 << k) - 1 - i]
        # Stop short at 2^(k-1) - 1, reverse, back up j steps, reverse, then cover the rest.
        for j in range(k - 1):
            back = (1 << (k - 1)) - (1 << j)
            best[i] = min(best[i], k + j + 1 + best[i - back])
    return best[target]
