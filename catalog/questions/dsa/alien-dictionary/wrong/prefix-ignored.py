def alien_order(words: list[str], k: int) -> str:
    # Wrong on purpose: a word that starts with the word before it is never treated as a problem.
    has = [[False] * k for _ in range(k)]
    indeg = [0] * k
    for a, b in zip(words, words[1:]):
        for x, y in zip(a, b):
            if x != y:
                u, v = ord(x) - 97, ord(y) - 97
                if not has[u][v]:
                    has[u][v] = True
                    indeg[v] += 1
                break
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
