def shortest_distance_after_queries(n: int, queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: assumes the cities after a new road are still reached by the original chain of roads.
    best = n - 1
    answer = []
    for u, v in queries:
        best = min(best, u + 1 + (n - 1 - v))
        answer.append(best)
    return answer
