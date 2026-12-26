def reorder_spaces(text: str) -> str:
    words = text.split()
    spaces = text.count(" ")
    if len(words) == 1:
        # One word has no gaps, so every space is a leftover.
        return words[0] + " " * spaces
    gaps = len(words) - 1
    each, leftover = divmod(spaces, gaps)
    line = words[0]
    for word in words[1:]:
        line += " " * each + word
    line += " " * leftover
    return line
