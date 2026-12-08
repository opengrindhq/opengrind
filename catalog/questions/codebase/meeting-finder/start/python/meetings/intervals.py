"""Lists of intervals of time.

An interval is a (start, end) pair of minutes. It holds start and every minute up to end, but not end itself, so
(600, 660) is 10:00 to 11:00 and 11:00 is outside it. Lists are kept in time order.
"""


def merge(intervals):
    """The same minutes as the given intervals, in time order, with overlapping and touching intervals joined."""
    out = []
    for start, end in sorted(intervals):
        if out and start <= out[-1][1]:
            out[-1] = (out[-1][0], end)
        else:
            out.append((start, end))
    return out


def subtract(windows, busy):
    """The parts of the windows that no busy interval covers.

    Both lists are in time order, and busy is merged: no two of its intervals overlap or touch.
    """
    out = []
    first = 0
    for w_start, w_end in windows:
        while first < len(busy) and busy[first][1] <= w_start:
            first += 1
        cursor = w_start
        i = first
        while i < len(busy) and busy[i][0] < w_end:
            b_start, b_end = busy[i]
            if b_start > cursor:
                out.append((cursor, b_start))
            cursor = max(cursor, b_end)
            i += 1
        if cursor < w_end:
            out.append((cursor, w_end))
    return out


def intersect(a, b):
    """The minutes that are in both lists. Neither list overlaps itself."""
    out = []
    i = j = 0
    while i < len(a) and j < len(b):
        start = max(a[i][0], b[j][0])
        end = min(a[i][1], b[j][1])
        if start < end:
            out.append((start, end))
            i += 1
            j += 1
        elif a[i][1] <= b[j][1]:
            i += 1
        else:
            j += 1
    return out

