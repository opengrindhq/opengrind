def connected_queries(positions: list[int], threshold: int, queries: list[list[int]]) -> list[bool]:
    n = len(positions)
    group = [-1] * n
    groups = 0
    for start in range(n):
        if group[start] != -1:
            continue
        group[start] = groups
        waiting = [start]
        while waiting:
            node = waiting.pop()
            here = positions[node]
            found = []
            for other in range(n):
                distance = abs(positions[other] - here)
                if distance <= threshold and group[other] == -1:
                    group[other] = groups
                    found.append(other)
            waiting.extend(found)
        groups += 1
    return [group[a] == group[b] for a, b in queries]
