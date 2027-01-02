from math import gcd


def max_gcd_after_replace(arrays: list[list[int]], bounds: list[int]) -> list[int]:
    answers = []
    for a, m in zip(arrays, bounds):
        n = len(a)
        if n == 1:
            answers.append(max(a[0], m))
            continue
        whole = 0
        for x in a:
            whole = gcd(whole, x)
        hi = max(a)
        top = min(m, hi)
        need = n - 1
        freq = [0] * (hi + 1)
        for x in a:
            freq[x] += 1
        best = whole
        for d in range(top, whole, -1):
            # Every element but at most one must be a multiple of d.
            hits = 0
            for k in range(d, hi + 1, d):
                hits += freq[k]
            if hits >= need:
                best = d
                break
        answers.append(best)
    return answers
