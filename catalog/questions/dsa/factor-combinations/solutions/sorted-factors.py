def get_factors(n):
    result = []

    def walk(left, smallest, path):
        # Factors come in non-decreasing order, and the last one is what is left over.
        f = smallest
        while f * f <= left:
            if left % f == 0:
                result.append(path + [f, left // f])
                walk(left // f, f, path + [f])
            f += 1

    walk(n, 2, [])
    return result
