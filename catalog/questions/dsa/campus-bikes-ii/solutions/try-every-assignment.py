def min_total_distance(workers, bikes):
    n, m = len(workers), len(bikes)
    used = [False] * m
    best = [None]

    def place(k, total):
        if k == n:
            if best[0] is None or total < best[0]:
                best[0] = total
            return
        wx, wy = workers[k]
        for j in range(m):
            if not used[j]:
                used[j] = True
                distance = abs(wx - bikes[j][0]) + abs(wy - bikes[j][1])
                reached = total + distance
                place(k + 1, reached)
                used[j] = False

    place(0, 0)
    return best[0]
