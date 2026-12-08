def combine(n, k):
    result = []
    current = []

    def walk(start):
        if len(current) == k:
            result.append(list(current))
            return
        # Past this value too few numbers remain to fill the choice.
        for value in range(start, n - (k - len(current)) + 2):
            current.append(value)
            walk(value + 1)
            current.pop()

    walk(1)
    return result
