def integer_break(n):
    def best(m):
        # The most a rest of m can give, kept whole or cut again.
        most = m
        for first in range(1, m):
            rest = m - first
            most = max(most, first * best(rest))
        return most

    answer = 0
    # n itself can't stay whole, so its first piece is always smaller than n.
    for first in range(1, n):
        rest = n - first
        rest_most = best(rest)
        product = first * rest_most
        answer = max(answer, product)
    return answer
