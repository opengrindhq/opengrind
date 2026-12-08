def split_loop_max(strings: list[str]) -> str:
    # Wrong on purpose: reads the list only in its given order, never backwards.
    best = ''
    pieces = [max(s, s[::-1]) for s in strings]
    n = len(strings)
    for i in range(n):
        middle = ''.join(pieces[(i + k) % n] for k in range(1, n))
        for t in (strings[i], strings[i][::-1]):
            for j in range(len(t) + 1):
                cand = t[j:] + middle + t[:j]
                if cand > best:
                    best = cand
    return best
