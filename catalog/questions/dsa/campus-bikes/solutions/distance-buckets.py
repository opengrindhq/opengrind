def assign_bikes(workers, bikes):
    n, m = len(workers), len(bikes)
    # Pairs grouped by Manhattan distance. Inside a group they stay in worker-then-bike order.
    groups = []
    for i, (wx, wy) in enumerate(workers):
        for j, (bx, by) in enumerate(bikes):
            across = abs(wx - bx)
            up = abs(wy - by)
            distance = across + up
            while len(groups) <= distance:
                groups.append([])
            groups[distance].append((i, j))
    answer = [-1] * n
    used = [False] * m
    left = n
    for d, group in enumerate(groups):
        for worker, bike in group:
            worker_free = answer[worker] == -1
            bike_free = not used[bike]
            if worker_free and bike_free:
                answer[worker] = bike
                used[bike] = True
                left -= 1
        if left == 0:
            break
    return answer
