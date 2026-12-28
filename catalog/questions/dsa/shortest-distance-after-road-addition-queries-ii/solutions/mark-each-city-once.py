def shortest_distance_after_queries(n, queries):
    # next_free[c] is c while no road skips city c; once one does, it points further along.
    next_free = list(range(n + 1))

    def find(at):
        while next_free[at] != at:
            # Shorten the way for later visits, then take the jump.
            next_free[at] = next_free[next_free[at]]
            at = next_free[at]
        return at

    skipped = 0
    answer = []
    for u, v in queries:
        first = u + 1
        found = find(first)
        while found < v:
            city = found
            next_free[city] = city + 1
            skipped += 1
            found = find(city + 1)
        answer.append(n - 1 - skipped)
    return answer
