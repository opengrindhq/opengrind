from math import gcd


def max_gcd_after_replace(arrays, bounds):
    # Wrong on purpose: the replacement is always the bound itself, X = M.
    answers = []
    for a, m in zip(arrays, bounds):
        n = len(a)
        if n == 1:
            answers.append(max(a[0], m))
            continue
        prefix = [0] * (n + 1)
        for i, x in enumerate(a):
            prefix[i + 1] = gcd(prefix[i], x)
        suffix = [0] * (n + 2)
        for i in range(n - 1, -1, -1):
            suffix[i] = gcd(suffix[i + 1], a[i])
        best = prefix[n]
        for i in range(n):
            rest = gcd(prefix[i], suffix[i + 1])
            best = max(best, gcd(rest, m))
        answers.append(best)
    return answers
