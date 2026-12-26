def reorder_spaces(text: str) -> str:
    # Wrong on purpose: no special case for one word, so it divides by 0 gaps and crashes.
    words = text.split()
    spaces = text.count(" ")
    gaps = len(words) - 1
    each, leftover = divmod(spaces, gaps)
    line = (" " * each).join(words)
    return line + " " * leftover
