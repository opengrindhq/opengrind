def palindromic_triangle(n: int) -> list[str]:
    # Wrong on purpose: the alphabet is built with range(ord('A'), ord('Z')), which stops at Y and misses Z.
    letters = ''.join(chr(c) for c in range(ord('A'), ord('Z')))
    rows = []
    for k in range(n):
        half = letters[:n - k]
        rows.append(half + half[::-1])
    return rows
