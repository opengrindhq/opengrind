def max_rectangle_area(x_coord, y_coord):
    n = len(x_coord)
    ys = sorted(set(y_coord))
    pos = {y: i for i, y in enumerate(ys)}
    size = 1
    while size < len(ys):
        size *= 2
    # tree holds, for each range of heights, the latest x line where a point sat there (-1 for none).
    tree = [-1] * (2 * size)
    last = [-1] * len(ys)
    order = sorted(range(n), key=lambda k: (x_coord[k], y_coord[k]))
    best = -1
    i = 0
    while i < n:
        X = x_coord[order[i]]
        j = i
        while j < n and x_coord[order[j]] == X:
            j += 1
        group = order[i:j]
        # Consecutive points on this line are the only candidates for the right side.
        for t in range(len(group) - 1):
            ya, yb = y_coord[group[t]], y_coord[group[t + 1]]
            ia, ib = pos[ya], pos[yb]
            left = last[ia]
            # Both corners on the left must be the latest points at their heights.
            if left < 0 or last[ib] != left:
                continue
            # No point may sit at a height strictly between, after the left line.
            lo, hi, top = ia + 1 + size, ib + size, -1
            while lo < hi:
                if lo & 1:
                    top = max(top, tree[lo])
                    lo += 1
                if hi & 1:
                    hi -= 1
                    top = max(top, tree[hi])
                lo >>= 1
                hi >>= 1
            if top >= left:
                continue
            best = max(best, (X - left) * (yb - ya))
        # Lines only update the memory after their own pairs are checked.
        for k in group:
            idx = pos[y_coord[k]]
            last[idx] = X
            node = idx + size
            while node:
                tree[node] = X
                node >>= 1
        i = j
    return best
