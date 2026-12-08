def number_of_lines(widths: list[int], s: str) -> list[int]:
    # Wrong on purpose: treats the text as one strip and cuts it every 100 pixels.
    total = sum(widths[ord(ch) - ord("a")] for ch in s)
    lines = (total + 99) // 100
    return [lines, total - 100 * (lines - 1)]
