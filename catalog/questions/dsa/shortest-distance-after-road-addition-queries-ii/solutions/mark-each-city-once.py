def shortest_distance_after_queries(n, queries):
    # next_free[x] is x while city x is unmarked; once marked, it points further along.
    next_free = list(range(n + 1))

    def find(x):
        while next_free[x] != x:
            next_free[x] = next_free[next_free[x]]
            x = next_free[x]
        return x

    skipped = 0
    answer = []
    for u, v in queries:
        x = find(u + 1)
        while x < v:
            skipped += 1
            next_free[x] = x + 1
            x = find(x + 1)
        answer.append(n - 1 - skipped)
    return answer
