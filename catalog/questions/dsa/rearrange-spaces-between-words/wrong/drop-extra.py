def reorder_spaces(text: str) -> str:
    # Wrong on purpose: the spaces that don't divide evenly are thrown away.
    words = text.split()
    spaces = text.count(" ")
    if len(words) == 1:
        return words[0] + " " * spaces
    gap = spaces // (len(words) - 1)
    return (" " * gap).join(words)
