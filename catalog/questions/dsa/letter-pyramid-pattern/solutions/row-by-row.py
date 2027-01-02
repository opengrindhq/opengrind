def print_pyramid(n: int) -> list[str]:
    rows = []
    for i in range(1, n + 1):
        letters = ' '.join(chr(ord('A') + k) for k in range(i))
        side = n - i  # one space on each side for every row still below
        pad = ' ' * side
        rows.append(pad + letters + pad)
    return rows
