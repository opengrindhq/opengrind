def count_pairs(n: int, edges: list[list[int]], queries: list[int]) -> list[int]:
    degree = [0] * (n + 1)
    shared = {}
    for u, v in edges:
        degree[u] += 1
        degree[v] += 1
        key = (min(u, v), max(u, v))
        shared[key] = shared.get(key, 0) + 1
    answers = []
    for q in queries:
        count = 0
        for a in range(1, n + 1):
            for b in range(a + 1, n + 1):
                both = shared.get((a, b), 0)
                load = degree[a] + degree[b] - both
                if load > q:
                    count += 1
        answers.append(count)
    return answers
