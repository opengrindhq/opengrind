def max_value_path(values: list[int], edges: list[list[int]], k: int) -> int:
    n = len(values)
    incoming = [[] for _ in range(n)]
    for u, v in edges:
        incoming[v].append(u)
    best_end = list(values)
    answer = max(values)
    for _ in range(k):
        next_end = [None] * n
        for v in range(n):
            candidates = [best_end[u] for u in incoming[v] if best_end[u] is not None]
            if candidates:
                next_end[v] = values[v] + max(candidates)
                answer = max(answer, next_end[v])
        best_end = next_end
    return answer
