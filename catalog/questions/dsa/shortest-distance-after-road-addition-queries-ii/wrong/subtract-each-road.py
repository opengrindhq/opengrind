def shortest_distance_after_queries(n, queries):
    # Wrong on purpose: credits every road with the cities it skips, even when an earlier road already skipped them.
    answer = []
    skipped = 0
    for u, v in queries:
        skipped += v - u - 1
        answer.append(n - 1 - skipped)
    return answer
