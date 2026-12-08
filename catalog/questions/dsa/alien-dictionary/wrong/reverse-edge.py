def alien_order(words: list[str], k: int) -> str:
    # Wrong on purpose: each before-after pair is recorded backwards.
    has = [[False] * k for _ in range(k)]
    indeg = [0] * k
    for a, b in zip(words, words[1:]):
        for x, y in zip(a, b):
            if x != y:
                u, v = ord(y) - 97, ord(x) - 97
                if not has[u][v]:
                    has[u][v] = True
                    indeg[v] += 1
                break
        else:
            if len(a) > len(b):
                return ""
    ready = [c for c in range(k) if indeg[c] == 0]
    out = []
    while ready:
        c = ready.pop()
        out.append(chr(97 + c))
        for d in range(k):
            if has[c][d]:
                indeg[d] -= 1
                if indeg[d] == 0:
                    ready.append(d)
    return "".join(out) if len(out) == k else ""
