def greatest_letter(s: str) -> str:
    seen = set(s)
    for upper in "ZYXWVUTSRQPONMLKJIHGFEDCBA":
        if upper in seen and upper.lower() in seen:
            return upper
    return ""
