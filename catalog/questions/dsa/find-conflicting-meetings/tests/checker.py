import bisect


def check(args, expected, actual):
    m = args["meetings"]
    n = len(m)
    if not isinstance(actual, list) or len(actual) != n:
        return False
    order = sorted(range(n), key=lambda i: m[i][0])
    starts = [m[i][0] for i in order]
    neg = float("-inf")
    # best1[k] and best2[k]: the largest and second largest end among the first k meetings in start order.
    best1 = [(neg, -1)]
    best2 = [neg]
    top, top_i, second = neg, -1, neg
    for i in order:
        e = m[i][1]
        if e > top:
            second = top
            top, top_i = e, i
        elif e > second:
            second = e
        best1.append((top, top_i))
        best2.append(second)

    def has_conflict(i):
        s, e = m[i]
        k = bisect.bisect_left(starts, e)
        if k == 0:
            return False
        value, idx = best1[k]
        other = best2[k] if idx == i else value
        return other > s

    for i in range(n):
        a = actual[i]
        if isinstance(a, bool) or not isinstance(a, int):
            return False
        if a == -1:
            if has_conflict(i):
                return False
            continue
        if a < 0 or a >= n or a == i:
            return False
        si, ei = m[i]
        sj, ej = m[a]
        if not max(si, sj) < min(ei, ej):
            return False
    return True
