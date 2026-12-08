def diamond(n: int) -> list[str]:
    # Wrong on purpose: the digit is the 1-based position modulo 10, so it wraps to 0 after 9.
    width = 2 * n - 1
    lines = []
    for r in range(width):
        half = n - 1 - abs(r - (n - 1))
        length = 2 * half + 1
        pad = n - 1 - half
        digits = ''.join(str(j % 10) for j in range(1, length + 1))
        lines.append(' ' * pad + digits)
    return lines
