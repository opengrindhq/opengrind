from math import isqrt


def get_factors(n):
    result = []

    def walk(left, smallest, path):
        # A factor past the square root would leave a partner smaller than itself: out of order.
        last = isqrt(left)
        for f in range(smallest, last + 1):
            if left % f != 0:
                continue
            rest = left // f
            result.append(path + [f, rest])
            path.append(f)
            # Pass f, not f + 1: the same factor may be used again, but never a smaller one.
            walk(rest, f, path)
            path.pop()

    walk(n, 2, [])
    return result
