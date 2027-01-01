def connected_queries(positions: list[int], threshold: int, queries: list[list[int]]) -> list[bool]:
    n = len(positions)
    order = sorted(range(n), key=lambda i: positions[i])
    group = [-1] * n
    current = 0
    group[order[0]] = current
    for k in range(1, n):
        node = order[k]
        left = positions[order[k - 1]]
        right = positions[node]
        gap = right - left
        if gap > threshold:
            current += 1
        group[node] = current
    answer = []
    for a, b in queries:
        answer.append(group[a] == group[b])
    return answer
