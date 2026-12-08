def reorder_spaces(text: str) -> str:
    # Wrong on purpose: the leftover spaces go in front instead of at the end.
    words = text.split()
    spaces = text.count(" ")
    if len(words) == 1:
        return words[0] + " " * spaces
    gap, leftover = divmod(spaces, len(words) - 1)
    return " " * leftover + (" " * gap).join(words)
