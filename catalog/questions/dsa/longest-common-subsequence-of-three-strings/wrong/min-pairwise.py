def pair_lcs(x: str, y: str) -> int:
    prev = [0] * (len(y) + 1)
    for ch in x:
        cur = [0]
        for j, cy in enumerate(y):
            if ch == cy:
                cur.append(prev[j] + 1)
            else:
                cur.append(max(prev[j + 1], cur[j]))
        prev = cur
    return prev[-1]


def lcs_of_three(a: str, b: str, c: str) -> int:
    # Wrong on purpose: the smallest of the three pairwise answers is taken.
    return min(pair_lcs(a, b), pair_lcs(a, c), pair_lcs(b, c))
