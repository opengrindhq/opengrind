import sys
from math import isqrt


def num_squares(n):
    # Taking away 1 each time makes the recursion n calls deep; raise the limit if needed, never lower it.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), n + 100))

    def fewest(rest):
        # Fewest squares that add up to exactly `rest`.
        if rest == 0:
            return 0
        best = rest  # all ones always works
        for k in range(isqrt(rest), 0, -1):
            square = k * k
            left = rest - square
            after = fewest(left)  # squares still needed after this one
            count = after + 1
            best = min(best, count)
        return best

    result = fewest(n)
    return result
