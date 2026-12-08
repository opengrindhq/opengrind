def separate_squares(squares: list[list[int]]) -> float:
    # Compress the x coordinates; the leaves of the tree are the gaps between neighbouring ones.
    xs = sorted({x for x, _, _ in squares} | {x + side for x, _, side in squares})
    index = {x: i for i, x in enumerate(xs)}
    leaves = len(xs) - 1
    size = 1
    while size < leaves:
        size *= 2
    # full[v] is the width of node v's span; cov[v] is how much of that span the union covers.
    # cnt[v] counts the squares that cover v's span as a whole.
    full = [0] * (2 * size)
    for i in range(leaves):
        full[size + i] = xs[i + 1] - xs[i]
    for v in range(size - 1, 0, -1):
        full[v] = full[2 * v] + full[2 * v + 1]
    cov = [0] * (2 * size)
    cnt = [0] * (2 * size)

    def refresh(v: int) -> None:
        if cnt[v] > 0:
            cov[v] = full[v]
        elif v >= size:
            cov[v] = 0
        else:
            cov[v] = cov[2 * v] + cov[2 * v + 1]

    def change(lo: int, hi: int, delta: int) -> None:
        # Add delta to the gaps lo .. hi-1, then refresh every node whose covered width may have changed.
        left, right = lo + size, hi + size
        first, last = left, right
        while left < right:
            if left & 1:
                cnt[left] += delta
                refresh(left)
                left += 1
            if right & 1:
                right -= 1
                cnt[right] += delta
                refresh(right)
            left >>= 1
            right >>= 1
        for v in (first >> 1, (last - 1) >> 1):
            while v:
                refresh(v)
                v >>= 1

    # Sweep the square edges from the bottom up. Between two consecutive edge heights the covered
    # width is constant, so the area below the line grows in a straight line there.
    events = []
    for x, y, side in squares:
        events.append((y, 1, index[x], index[x + side]))
        events.append((y + side, -1, index[x], index[x + side]))
    events.sort()
    slabs = []  # (bottom, top, covered width)
    i = 0
    while i < len(events):
        y = events[i][0]
        while i < len(events) and events[i][0] == y:
            _, delta, lo, hi = events[i]
            change(lo, hi, delta)
            i += 1
        if i < len(events):
            slabs.append((y, events[i][0], cov[1]))

    total = sum(width * (top - bottom) for bottom, top, width in slabs)
    below = 0
    for bottom, top, width in slabs:
        area = width * (top - bottom)
        if 2 * (below + area) >= total:
            return bottom + (total - 2 * below) / (2 * width)
        below += area
    return float(slabs[-1][1])
