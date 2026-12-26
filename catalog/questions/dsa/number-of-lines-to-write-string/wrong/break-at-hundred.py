def number_of_lines(widths: list[int], s: str) -> list[int]:
    # Wrong on purpose: starts a new line for a letter that makes the line exactly 100 pixels, though it fits.
    lines = 1
    width = 0
    for ch in s:
        w = widths[ord(ch) - ord("a")]
        needed = width + w
        if needed >= 100:
            lines += 1
            width = w
        else:
            width = needed
    return [lines, width]
