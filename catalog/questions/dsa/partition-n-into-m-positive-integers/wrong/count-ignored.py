def partition_into_parts(n, m):
    # Wrong on purpose: stops at the right total and never checks how many parts it used.
    result = []

    def build(remaining, smallest, current):
        if remaining == 0:
            result.append(current[:])
            return
        for p in range(smallest, remaining + 1):
            current.append(p)
            build(remaining - p, p, current)
            current.pop()

    build(n, 1, [])
    return result
