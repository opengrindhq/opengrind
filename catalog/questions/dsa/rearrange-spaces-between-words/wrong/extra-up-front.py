def reorder_spaces(text: str) -> str:
    # Wrong on purpose: the leftover spaces go in front instead of at the end.
    words = text.split()
    spaces = text.count(" ")
    if len(words) == 1:
        return words[0] + " " * spaces
    gaps = len(words) - 1
    each, leftover = divmod(spaces, gaps)
    line = (" " * each).join(words)
    return " " * leftover + line
