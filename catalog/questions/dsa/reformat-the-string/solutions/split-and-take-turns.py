def reformat(s: str) -> str:
    letters = [c for c in s if c.isalpha()]
    digits = [c for c in s if c.isdigit()]
    if abs(len(letters) - len(digits)) > 1:
        return ""
    if len(letters) < len(digits):
        letters, digits = digits, letters
    out = []
    for i, c in enumerate(letters):
        out.append(c)
        if i < len(digits):
            out.append(digits[i])
    return "".join(out)
