def reorder_spaces(text: str) -> str:
    # Wrong on purpose: the leftover spaces are thrown away.
    words = text.split()
    spaces = text.count(" ")
    if len(words) == 1:
        return words[0] + " " * spaces
    gaps = len(words) - 1
    each = spaces // gaps
    line = (" " * each).join(words)
    return line
