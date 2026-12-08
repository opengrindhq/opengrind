def backspace_compare(s: str, t: str) -> bool:
    # Wrong on purpose: drops the # marks but forgets that each one also erases the letter before it.
    return s.replace("#", "") == t.replace("#", "")
