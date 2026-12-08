def reverse_only_letters(s: str) -> str:
    letters = [c for c in s if c.isalpha()]
    out = []
    for c in s:
        if c.isalpha():
            out.append(letters.pop())
        else:
            out.append(c)
    return "".join(out)
