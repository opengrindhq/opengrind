def reformat(s: str) -> str:
    # Wrong on purpose: never checks the sizes, so whatever is left over is added at the end.
    letters = [c for c in s if c.isalpha()]
    digits = [c for c in s if c.isdigit()]
    if not letters or not digits:
        return ""
    out = []
    for i in range(max(len(letters), len(digits))):
        if i < len(letters):
            out.append(letters[i])
        if i < len(digits):
            out.append(digits[i])
    return "".join(out)
