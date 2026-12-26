def number_of_lines(widths: list[int], s: str) -> list[int]:
    lines = 1
    width = 0
    for ch in s:
        w = widths[ord(ch) - ord("a")]
        needed = width + w
        if needed > 100:
            lines += 1
            width = w
        else:
            width = needed
    return [lines, width]
