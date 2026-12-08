def reorder_spaces(text: str) -> str:
    # Wrong on purpose: no special case for one word, so the division by zero crashes.
    words = text.split()
    spaces = text.count(" ")
    gap, leftover = divmod(spaces, len(words) - 1)
    return (" " * gap).join(words) + " " * leftover
