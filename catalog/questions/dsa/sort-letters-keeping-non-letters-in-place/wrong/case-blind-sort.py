def sort_letters(s: str) -> str:
    # Wrong on purpose: letters are sorted ignoring case, so a and A keep their original order.
    letters = iter(sorted((c for c in s if c.isalpha()), key=str.lower))
    return "".join(next(letters) if c.isalpha() else c for c in s)
