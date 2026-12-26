def min_distinguishing_columns(strings: list[str]) -> int:
    n = len(strings)
    k = len(strings[0])
    # One bit for each pair of strings. A position's mask holds the pairs it tells apart.
    masks = [0] * k
    everyone = 0
    bit = 0
    for i in range(n):
        for j in range(i + 1, n):
            for c in range(k):
                if strings[i][c] != strings[j][c]:
                    masks[c] |= 1 << bit
            everyone |= 1 << bit
            bit += 1
    columns = list({m for m in masks if m})
    seen = {everyone}
    level = [everyone]
    steps = 0
    while True:
        steps += 1
        nxt = []
        for s in level:
            for m in columns:
                # s: the pairs still tied. t: the ones left after checking this position too.
                t = s & ~m
                if t == 0:
                    return steps
                if t != s and t not in seen:
                    seen.add(t)
                    nxt.append(t)
        level = nxt
