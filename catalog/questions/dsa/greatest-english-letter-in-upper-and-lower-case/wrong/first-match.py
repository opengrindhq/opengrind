def greatest_letter(s: str) -> str:
    # Wrong on purpose: returns the first letter that appears in both forms, not the greatest.
    for ch in s:
        if ch.swapcase() in s:
            return ch.upper()
    return ""
