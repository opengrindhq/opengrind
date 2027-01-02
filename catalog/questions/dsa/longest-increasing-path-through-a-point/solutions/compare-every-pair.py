def max_path_length(coordinates: list[list[int]], k: int) -> int:
    n = len(coordinates)
    order = sorted(range(n), key=lambda i: coordinates[i][0])
    # before[end]: the most points in a path that ends at point end.
    before = [0] * n
    for a in range(n):
        end = order[a]
        lead = 0  # the longest path ending lower left of it
        for q in order[:a]:
            if coordinates[q][0] < coordinates[end][0] and coordinates[q][1] < coordinates[end][1]:
                lead = max(lead, before[q])
        before[end] = lead + 1
    # after[start]: the most points in a path that starts at point start.
    after = [0] * n
    for a in range(n - 1, -1, -1):
        start = order[a]
        tail = 0  # the longest path starting upper right of it
        for q in order[a + 1:]:
            if coordinates[q][0] > coordinates[start][0] and coordinates[q][1] > coordinates[start][1]:
                tail = max(tail, after[q])
        after[start] = tail + 1
    return before[k] + after[k] - 1
