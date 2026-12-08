def print_pyramid(n: int) -> list[str]:
    # Wrong on purpose: pads by the letter count instead of the character width.
    width = 2 * n - 1
    rows = []
    for i in range(1, n + 1):
        letters = ' '.join(chr(ord('A') + k) for k in range(i))
        pad = ' ' * ((width - i) // 2)
        rows.append(pad + letters + pad)
    return rows
