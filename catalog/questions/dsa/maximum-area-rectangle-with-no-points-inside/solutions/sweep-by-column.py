from bisect import bisect_left


def latest_between(tree, lo, hi):
    # The latest line stored at the places lo up to hi - 1 of the tree's bottom row.
    latest = -1
    while lo < hi:
        if lo & 1:
            latest = max(latest, tree[lo])
            lo += 1
        if hi & 1:
            hi -= 1
            latest = max(latest, tree[hi])
        lo >>= 1
        hi >>= 1
    return latest


def max_rectangle_area(x_coord, y_coord):
    points = sorted(zip(x_coord, y_coord))
    ys = sorted(set(y_coord))
    place = {y: k for k, y in enumerate(ys)}
    size = 1
    while size < len(ys):
        size *= 2
    # last holds, for each height, the latest line with a point there (-1 for none).
    # tree holds the same for each range of heights.
    last = [-1] * len(ys)
    tree = [-1] * (2 * size)
    best = -1
    start = 0
    while start < len(points):
        line = points[start][0]
        end = bisect_left(points, (line + 1, 0))  # where the next line's points start
        heights = [y for _, y in points[start:end]]
        # Only neighbours on this line can form a right side.
        for bottom, top in zip(heights, heights[1:]):
            low, high = place[bottom], place[top]
            left, left_top = last[low], last[high]
            # Both left corners must be the latest points at their heights.
            if left < 0 or left_top != left:
                continue
            # No height strictly between may have a point on the left line or after it.
            between = latest_between(tree, low + 1 + size, high + size)
            if between >= left:
                continue
            area = (line - left) * (top - bottom)
            best = max(best, area)
        # Store the line only after its own pairs are checked.
        for y in heights:
            last[place[y]] = line
            leaf = place[y] + size
            for level in range(size.bit_length()):
                tree[leaf >> level] = line  # the box, then each circle above it
        start = end
    return best
