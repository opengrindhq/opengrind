def combine(n, k):
    result = []
    current = []

    def walk(start):
        if len(current) == k:
            result.append(list(current))
            return
        needed = k - len(current)
        # Past this value too few numbers remain to fill the choice.
        last = n - needed + 1
        for value in range(start, last + 1):
            current.append(value)
            walk(value + 1)
            current.pop()

    walk(1)
    return result
