def racecar(target: int) -> int:
    best = [0] * (target + 1)  # best[i]: instructions in the shortest program for distance i
    for i in range(1, target + 1):
        k = i.bit_length()
        spot = (1 << k) - 1  # k accelerations stop here, at i or just past it
        rest = spot - i
        if rest == 0:
            best[i] = k
            continue
        # Overshoot: k A's to spot, one R, then drive back the rest.
        used = k + 1
        cost = used + best[rest]
        best[i] = cost
        # Stop short: k - 1 A's, R, j A's backward, R, then drive on for the rest.
        for j in range(k - 1):
            land = (1 << (k - 1)) - 1
            back = (1 << j) - 1
            spot = land - back
            rest = i - spot
            used = (k - 1) + 1 + j + 1
            cost = used + best[rest]
            best[i] = min(best[i], cost)
    return best[target]
