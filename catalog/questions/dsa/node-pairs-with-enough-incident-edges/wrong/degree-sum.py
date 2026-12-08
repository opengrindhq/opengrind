def count_pairs(n: int, edges: list[list[int]], queries: list[int]) -> list[int]:
    # Wrong on purpose: a road that joins a pair is counted twice in that pair's load.
    degree = [0] * (n + 1)
    for u, v in edges:
        degree[u] += 1
        degree[v] += 1
    road_counts = sorted(degree[1:])
    answers = []
    for q in queries:
        count = 0
        lo, hi = 0, n - 1
        while lo < hi:
            if road_counts[lo] + road_counts[hi] > q:
                count += hi - lo
                hi -= 1
            else:
                lo += 1
        answers.append(count)
    return answers
