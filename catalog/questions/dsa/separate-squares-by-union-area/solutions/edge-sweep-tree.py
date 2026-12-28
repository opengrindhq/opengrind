def separate_squares(squares: list[list[int]]) -> float:
    # Compress the x coordinates; the leaves of the tree are the gaps between neighbouring ones.
    xs = sorted({x for x, _, _ in squares} | {x + side for x, _, side in squares})
    index = {x: i for i, x in enumerate(xs)}
    leaves = len(xs) - 1
    size = 1
    while size < leaves:
        size *= 2
    # full[v] is the width of node v's span; cov[v] is how much of that span the union covers.
    # cnt[v] counts the squares put on node v itself; each covers its whole span.
    gaps = [right - left for left, right in zip(xs, xs[1:])]
    full = [0] * size + gaps + [0] * (size - leaves)
    for v in range(size - 1, 0, -1):
        full[v] = full[2 * v] + full[2 * v + 1]
    cov = [0] * (2 * size)
    cnt = [0] * (2 * size)

    def redo(v: int) -> None:
        if cnt[v] > 0:
            cov[v] = full[v]
        else:
            cov[v] = 0 if v >= size else cov[2 * v] + cov[2 * v + 1]

    def change(lo: int, hi: int, delta: int) -> None:
        # Add delta to the gaps lo .. hi-1, then redo every node whose covered width may have changed.
        left, right = lo + size, hi + size
        while left < right:
            if left & 1:
                cnt[left] += delta
                redo(left)
                left += 1
            if right & 1:
                right -= 1
                cnt[right] += delta
                redo(right)
            left >>= 1
            right >>= 1
        for v in ((lo + size) >> 1, (hi + size - 1) >> 1):
            while v:
                redo(v)
                v >>= 1

    # Each event is (height, +1 for a bottom edge or -1 for a top edge, first gap, gap after the last).
    events = [(y, 1, index[x], index[x + side]) for x, y, side in squares]
    events += [(y + side, -1, index[x], index[x + side]) for x, y, side in squares]
    events.sort()

    # Sweep a line up through the edges. Between two edge heights the covered width stays the same.
    bands = []  # (bottom, top, covered width)
    total = 0
    i = 0
    while i < len(events):
        bottom = events[i][0]
        while i < len(events) and events[i][0] == bottom:
            delta, lo, hi = events[i][1:]
            change(lo, hi, delta)
            i += 1
        if i < len(events):
            top = events[i][0]
            width = cov[1]
            total += width * (top - bottom)
            bands.append((bottom, top, width))

    # Climb the bands until half of the covered area is below, then solve inside that band.
    half = total / 2
    below = 0
    for low, high, covered in bands:
        gain = covered * (high - low)
        if below + gain >= half:
            return low + (half - below) / covered
        below += gain
    return float(bands[-1][1])
