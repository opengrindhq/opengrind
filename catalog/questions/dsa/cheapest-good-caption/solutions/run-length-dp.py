from array import array

BIG = 1 << 60


def min_cost_good_caption(caption):
    n = len(caption)
    if n < 3:
        return ""
    s = [ord(ch) - 97 for ch in caption]
    # f[k][i][c]: the cheapest finish of positions i..n-1 when position i-1 holds letter c
    # and its run has length k (k = 3 stands for three or more).
    f1 = [None] * (n + 1)
    f2 = [None] * (n + 1)
    f3 = [None] * (n + 1)
    f1[n] = array("q", [BIG] * 26)
    f2[n] = array("q", [BIG] * 26)
    f3[n] = array("q", [0] * 26)
    letters = range(26)
    for i in range(n - 1, -1, -1):
        si = s[i]
        cost = [abs(si - c) for c in letters]
        a1, a2, a3 = f1[i + 1], f2[i + 1], f3[i + 1]
        # starting a new run of letter d at position i
        start = [cost[d] + a1[d] for d in letters]
        b1 = min(start)
        i1 = start.index(b1)
        b2 = min(start[d] for d in letters if d != i1)
        f1[i] = array("q", [cost[c] + a2[c] for c in letters])
        f2[i] = array("q", [cost[c] + a3[c] for c in letters])
        f3[i] = array("q", [min(cost[c] + a3[c], b2 if c == i1 else b1) for c in letters])
    tables = {1: f1, 2: f2, 3: f3}
    best = min(abs(s[0] - d) + f1[1][d] for d in letters)
    if best >= BIG:
        return ""
    out = []
    prev, prev_run, value = None, 0, best
    for i in range(n):
        si = s[i]
        for d in letters:
            cost = abs(si - d)
            if prev is None:
                total, run = cost + f1[i + 1][d], 1
            elif d == prev:
                run = min(prev_run + 1, 3)
                total = cost + tables[run][i + 1][d]
            elif prev_run == 3:
                total, run = cost + f1[i + 1][d], 1
            else:
                continue
            if total == value:
                out.append(chr(97 + d))
                prev, prev_run, value = d, run, total - cost
                break
    return "".join(out)
