def min_total_distance(workers, bikes):
    n, m = len(workers), len(bikes)
    # best[mask] is the least total for giving the first popcount(mask) workers exactly the bikes in mask.
    # -1 marks a mask that no assignment reaches.
    best = [-1] * (1 << m)
    best[0] = 0
    answer = -1
    for mask in range(1 << m):
        if best[mask] < 0:
            continue
        k = bin(mask).count("1")
        if k == n:
            if answer < 0 or best[mask] < answer:
                answer = best[mask]
            continue
        wx, wy = workers[k]
        for j in range(m):
            if mask >> j & 1:
                continue
            distance = abs(wx - bikes[j][0]) + abs(wy - bikes[j][1])
            cost = best[mask] + distance
            nxt = mask | (1 << j)
            best[nxt] = kept = cost if best[nxt] < 0 else min(best[nxt], cost)
    return answer
