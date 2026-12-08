def diamond(n: int) -> list[str]:
    width = 2 * n - 1
    lines = []
    for r in range(width):
        half = n - 1 - abs(r - (n - 1))
        length = 2 * half + 1
        pad = n - 1 - half
        digits = ''.join(str(j % 9 + 1) for j in range(length))
        lines.append(' ' * pad + digits)
    return lines
