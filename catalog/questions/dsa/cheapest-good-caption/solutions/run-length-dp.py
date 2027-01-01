BIG = float("inf")


def min_cost_good_caption(caption):
    n = len(caption)
    if n < 3:
        return ""
    s = [ord(ch) - 97 for ch in caption]
    # fk[i][c], for k = 1, 2, 3: the cheapest finish of positions i..n-1 when position i-1 holds letter c
    # and its run has length k (k = 3 stands for three or more).
    f1 = [None] * (n + 1)
    f2 = [None] * (n + 1)
    f3 = [None] * (n + 1)
    f1[n] = f2[n] = [BIG] * 26
    f3[n] = [0] * 26
    letters = range(26)
    for i in range(n - 1, -1, -1):
        cost = [abs(s[i] - c) for c in letters]
        a1, a2, a3 = f1[i + 1], f2[i + 1], f3[i + 1]
        # starting a new run of letter d at position i
        start = [cost[d] + a1[d] for d in letters]
        b1 = min(start)
        i1 = start.index(b1)
        b2 = min([start[d] for d in letters if d != i1])
        f1[i] = [cost[c] + a2[c] for c in letters]
        f2[i] = [cost[c] + a3[c] for c in letters]
        f3[i] = [min(cost[c] + a3[c], b2 if c == i1 else b1) for c in letters]
    if b1 >= BIG:
        return ""
    out = []
    prev, prev_run, value = None, 0, b1  # the first letter always starts a run, so b1 is the cheapest total
    for j in range(n):
        if prev_run in (1, 2):
            d = prev  # the run is too short to end here
        else:
            total = [abs(s[j] - d) + f1[j + 1][d] for d in letters]
            if prev_run == 3:
                total[prev] = abs(s[j] - prev) + f3[j + 1][prev]
            d = total.index(value)  # the earliest letter that still reaches the cheapest total
        prev_run = min(prev_run + 1, 3) if d == prev else 1
        price = abs(s[j] - d)
        prev, value = d, value - price
        out.append(chr(97 + d))
    return "".join(out)
