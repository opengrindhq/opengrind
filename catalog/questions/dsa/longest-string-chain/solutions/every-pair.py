def longest_str_chain(words):
    ordered = sorted(set(words), key=len)
    best = {}
    for b in ordered:
        parents = [
            best[a]
            for a in ordered
            if len(a) == len(b) - 1 and any(b[:i] + b[i + 1:] == a for i in range(len(b)))
        ]
        best[b] = 1 + max(parents, default=0)
    return max(best.values())
