from collections import deque


def possible_bipartition(n: int, dislikes: list[list[int]]) -> bool:
    graph = [[] for _ in range(n + 1)]
    for a, b in dislikes:
        graph[a].append(b)
        graph[b].append(a)
    colour = [-1] * (n + 1)
    for start in range(1, n + 1):
        if colour[start] != -1:
            continue
        colour[start] = 0
        queue = deque([start])
        while queue:
            person = queue.popleft()
            for other in graph[person]:
                if colour[other] == -1:
                    colour[other] = 1 - colour[person]
                    queue.append(other)
                elif colour[other] == colour[person]:
                    return False
    return True
