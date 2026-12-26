def reverse_only_letters(s: str) -> str:
    letters = [c for c in s if c.isalpha()]
    out = []
    for c in s:
        if c.isalpha():
            taken = letters.pop()  # the last letter not used yet
            out.append(taken)
        else:
            out.append(c)
    return "".join(out)
