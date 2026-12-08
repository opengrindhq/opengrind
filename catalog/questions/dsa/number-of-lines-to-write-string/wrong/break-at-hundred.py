def number_of_lines(widths: list[int], s: str) -> list[int]:
    # Wrong on purpose: starts a new line once a line reaches 100 pixels, even when it would fit exactly.
    lines = 1
    width = 0
    for ch in s:
        w = widths[ord(ch) - ord("a")]
        if width + w >= 100:
            lines += 1
            width = w
        else:
            width += w
    return [lines, width]
