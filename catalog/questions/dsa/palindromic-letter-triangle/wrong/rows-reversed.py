def palindromic_triangle(n: int) -> list[str]:
    # Wrong on purpose: the rows are built narrowest first and the list is never reversed.
    letters = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ'
    rows = []
    for k in range(n):
        half = letters[:k + 1]
        rows.append(half + half[::-1])
    return rows
