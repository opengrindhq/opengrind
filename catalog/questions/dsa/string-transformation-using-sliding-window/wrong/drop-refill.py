def transform_string(s: str, k: int) -> str:
    # Wrong on purpose: the group is never refilled, so it shrinks after each removal.
    window = list(s[:k])
    rest = list(s[k:])
    out = []
    while window:
        smallest = min(window)
        window.remove(smallest)
        out.append(smallest)
    return ''.join(out + sorted(rest))
