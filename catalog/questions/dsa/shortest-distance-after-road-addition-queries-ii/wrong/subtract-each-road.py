def shortest_distance_after_queries(n, queries):
    # Wrong on purpose: credits every road with the cities it skips, even when an earlier road already skipped them.
    answer = []
    skipped = 0
    for u, v in queries:
        under = v - u - 1
        skipped += under
        answer.append(n - 1 - skipped)
    return answer
