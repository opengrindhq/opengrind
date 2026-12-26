def reformat(s: str) -> str:
    # Wrong on purpose: always starts with a letter, even when the digits are the bigger pile.
    letters = [c for c in s if c.isalpha()]
    digits = [c for c in s if c.isdigit()]
    if abs(len(letters) - len(digits)) > 1:
        return ""
    out = []
    for i in range(max(len(letters), len(digits))):
        if i < len(letters):
            out.append(letters[i])
        if i < len(digits):
            out.append(digits[i])
    return "".join(out)
