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
    # Wrong on purpose: the third string is ignored.
    return pair_lcs(a, b)
