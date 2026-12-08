def remove_occurrences(s: str, part: str) -> str:
    # Wrong on purpose: one pass over the text. A cut can join pieces into a new copy, and that is never looked at.
    return s.replace(part, "")
