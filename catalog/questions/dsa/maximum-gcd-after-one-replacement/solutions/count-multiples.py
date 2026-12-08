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
        top = min(m, max(a))
        freq = [0] * (max(a) + 1)
        for x in a:
            freq[x] += 1
        best = whole
        for d in range(top, best, -1):
            # Every element but at most one must be a multiple of d.
            if sum(freq[d::d]) >= n - 1:
                best = d
                break
        answers.append(best)
    return answers
