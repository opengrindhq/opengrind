def transform_string(s: str, k: int) -> str:
    # Wrong on purpose: the group is never refilled, so it shrinks after each removal.
    window = list(s[:k])
    rest = list(s[k:])
    out = []
    while window:
        letter = min(window)
        window.remove(letter)
        out.append(letter)
    for letter in sorted(rest):
        out.append(letter)
    return ''.join(out)
