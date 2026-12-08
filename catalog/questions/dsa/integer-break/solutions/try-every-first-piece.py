def integer_break(n):
    def best(m):
        # The best product for m, where m may stay whole as a single piece.
        result = m
        for first in range(1, m):
            result = max(result, first * best(m - first))
        return result

    return max(first * best(n - first) for first in range(1, n))
