def reorder_spaces(text: str) -> str:
    words = text.split()
    spaces = text.count(" ")
    if len(words) == 1:
        # No gaps to share the spaces, so they all trail the one word.
        return words[0] + " " * spaces
    gap, leftover = divmod(spaces, len(words) - 1)
    return (" " * gap).join(words) + " " * leftover
