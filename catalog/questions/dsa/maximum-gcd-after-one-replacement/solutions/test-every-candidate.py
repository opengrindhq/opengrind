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
        need = n - 1
        best = whole
        for d in range(top, whole, -1):
            left = [x % d for x in a]
            hits = left.count(0)
            if hits >= need:
                best = d
                break
        answers.append(best)
    return answers
