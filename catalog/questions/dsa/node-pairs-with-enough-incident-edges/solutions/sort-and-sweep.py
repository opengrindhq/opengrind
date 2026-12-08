from bisect import bisect_right


def count_pairs(n: int, edges: list[list[int]], queries: list[int]) -> list[int]:
    degree = [0] * (n + 1)
    shared = {}
    for u, v in edges:
        degree[u] += 1
        degree[v] += 1
        key = (u, v) if u < v else (v, u)
        shared[key] = shared.get(key, 0) + 1
    road_counts = sorted(degree[1:])
    # A joined pair's degree sum counts its shared roads twice; keep the sums and the true loads, both sorted.
    sums = sorted(degree[a] + degree[b] for a, b in shared)
    true_loads = sorted(degree[a] + degree[b] - c for (a, b), c in shared.items())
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
        # Joined pairs were counted by their degree sum; drop those whose true load is at most q.
        count -= (len(sums) - bisect_right(sums, q)) - (len(true_loads) - bisect_right(true_loads, q))
        answers.append(count)
    return answers
