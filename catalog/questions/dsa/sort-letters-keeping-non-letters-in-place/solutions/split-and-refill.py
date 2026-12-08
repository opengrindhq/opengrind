def sort_letters(s: str) -> str:
    upper = sorted(c for c in s if "A" <= c <= "Z")
    lower = sorted(c for c in s if "a" <= c <= "z")
    letters = iter(upper + lower)
    return "".join(next(letters) if "a" <= c <= "z" or "A" <= c <= "Z" else c for c in s)
