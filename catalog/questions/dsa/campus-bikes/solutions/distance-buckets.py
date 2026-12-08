def assign_bikes(workers, bikes):
    n, m = len(workers), len(bikes)
    # Pairs grouped by Manhattan distance. Inside a group they stay in worker-then-bike order.
    groups = [[] for _ in range(2000)]
    for i, (wx, wy) in enumerate(workers):
        for j, (bx, by) in enumerate(bikes):
            groups[abs(wx - bx) + abs(wy - by)].append((i, j))
    answer = [-1] * n
    bike_used = [False] * m
    left = n
    for group in groups:
        for i, j in group:
            if answer[i] == -1 and not bike_used[j]:
                answer[i] = j
                bike_used[j] = True
                left -= 1
        if left == 0:
            break
    return answer
