def greatest_letter(s: str) -> str:
    seen = set(s)
    for upper in "ZYXWVUTSRQPONMLKJIHGFEDCBA":
        lower = upper.lower()
        if upper in seen and lower in seen:
            return upper
    return ""
