def print_pyramid(n: int) -> list[str]:
    rows = []
    for i in range(1, n + 1):
        letters = ' '.join(chr(ord('A') + k) for k in range(i))
        pad = ' ' * (n - i)
        rows.append(pad + letters + pad)
    return rows
