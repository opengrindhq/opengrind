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
    # A joined pair's plain sum counts its shared roads twice. Keep the sums and the true loads, both sorted.
    sums = []
    true_loads = []
    for (a, b), both in shared.items():
        joined_sum = degree[a] + degree[b]
        load = joined_sum - both
        sums.append(joined_sum)
        true_loads.append(load)
    sums.sort()
    true_loads.sort()
    answers = []
    for q in queries:
        count = 0
        lo, hi = 0, n - 1
        while lo < hi:
            partners = hi - lo
            pair_sum = road_counts[lo] + road_counts[hi]
            if pair_sum > q:
                count += partners
                hi -= 1
            else:
                lo += 1
        # The sweep counted joined pairs by their plain sum. Drop those whose true load is at most q.
        by_sum = len(sums) - bisect_right(sums, q)
        by_load = len(true_loads) - bisect_right(true_loads, q)
        wrong = by_sum - by_load
        answer = count - wrong
        answers.append(answer)
    return answers
