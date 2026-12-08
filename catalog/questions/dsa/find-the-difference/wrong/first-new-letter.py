def find_the_difference(s: str, t: str) -> str:
    # Wrong on purpose: returns the first letter of t that s does not contain, so a repeated added letter is missed.
    seen = set(s)
    for ch in t:
        if ch not in seen:
            return ch
    return ""
