def palindromic_triangle(n: int) -> list[str]:
    letters = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ'
    rows = []
    for k in range(n):
        half = letters[:n - k]
        rows.append(half + half[::-1])
    return rows
