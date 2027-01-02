def diamond(n: int) -> list[str]:
    width = 2 * n - 1
    middle = n - 1
    lines = []
    for r in range(width):
        pad = abs(r - middle)
        half = middle - pad
        length = half + 1 + half
        digits = ''.join(str(p % 9 + 1) for p in range(length))
        lines.append(' ' * pad + digits)
    return lines
