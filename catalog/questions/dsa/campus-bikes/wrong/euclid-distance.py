def assign_bikes(workers, bikes):
    # Wrong on purpose: ranks pairs by squared straight-line distance instead of Manhattan distance.
    pairs = sorted(
        ((workers[i][0] - bikes[j][0]) ** 2 + (workers[i][1] - bikes[j][1]) ** 2, i, j)
        for i in range(len(workers))
        for j in range(len(bikes))
    )
    answer = [-1] * len(workers)
    used = [False] * len(bikes)
    for _, i, j in pairs:
        if answer[i] == -1 and not used[j]:
            answer[i] = j
            used[j] = True
    return answer
