def first_repeated(s: str) -> str:
    # Wrong on purpose: returns the letter whose second copy comes first.
    seen = set()
    for ch in s:
        if ch in seen:
            return ch
        seen.add(ch)
    return '%'
