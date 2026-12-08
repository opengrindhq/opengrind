def split_loop_max(strings: list[str]) -> str:
    best = ''
    n = len(strings)
    for seq in (strings, strings[::-1]):
        pieces = [max(s, s[::-1]) for s in seq]
        for i in range(n):
            middle = ''.join(pieces[(i + k) % n] for k in range(1, n))
            for t in (seq[i], seq[i][::-1]):
                for j in range(len(t) + 1):
                    cand = t[j:] + middle + t[:j]
                    if cand > best:
                        best = cand
    return best
