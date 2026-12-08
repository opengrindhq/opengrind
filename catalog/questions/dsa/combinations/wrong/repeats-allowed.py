def combine(n, k):
    # Wrong on purpose: the next number may be the same one just chosen, so a number can repeat.
    result = []
    current = []

    def walk(start):
        if len(current) == k:
            result.append(list(current))
            return
        for value in range(start, n + 1):
            current.append(value)
            walk(value)
            current.pop()

    walk(1)
    return result
