def get_results(queries: list[list[int]]) -> list[bool]:
    # Node i covers a span of positions. It stores the first and last obstacle inside it (-1 when none)
    # and the widest piece between two obstacles inside it.
    top = max(q[1] for q in queries) + 2
    size = 1
    while size < top:
        size *= 2
    first = [-1] * (2 * size)
    last = [-1] * (2 * size)
    widest = [0] * (2 * size)

    def put_obstacle(pos):
        i = pos + size
        first[i] = last[i] = pos
        i //= 2
        while i:
            left, right = 2 * i, 2 * i + 1
            if first[left] < 0:
                first[i], last[i], widest[i] = first[right], last[right], widest[right]
            elif first[right] < 0:
                first[i], last[i], widest[i] = first[left], last[left], widest[left]
            else:
                first[i], last[i] = first[left], last[right]
                widest[i] = max(widest[left], widest[right], first[right] - last[left])
            i //= 2

    # The start of the line behaves like an obstacle at 0.
    spot = 0
    put_obstacle(spot)
    results = []
    for query in queries:
        if query[0] == 1:
            spot = query[1]
            put_obstacle(spot)
            continue
        x, block = query[1], query[2]
        # Nodes covering positions 0 to x, left to right.
        lo, hi = size, x + 1 + size
        left_nodes, right_nodes = [], []
        while lo < hi:
            if lo & 1:
                left_nodes.append(lo)
                lo += 1
            if hi & 1:
                hi -= 1
                right_nodes.append(hi)
            lo //= 2
            hi //= 2
        nodes = left_nodes + right_nodes[::-1]
        # best is the widest piece so far, and end is the last obstacle so far.
        best, end = 0, -1
        for node in nodes:
            if first[node] < 0:
                continue
            best = max(best, widest[node])
            if end >= 0:
                gap = first[node] - end
                best = max(best, gap)
            end = last[node]
        # The last piece runs from the last obstacle up to x.
        tail = x - end
        results.append(max(best, tail) >= block)
    return results
