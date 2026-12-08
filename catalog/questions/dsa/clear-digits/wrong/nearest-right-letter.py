def clear_digits(s: str) -> str:
    # Wrong on purpose: each digit takes the nearest letter to its right instead of its left.
    chars = list(s)
    while True:
        d = next((i for i, ch in enumerate(chars) if ch.isdigit()), None)
        if d is None:
            return "".join(chars)
        j = d + 1
        while j < len(chars) and chars[j].isdigit():
            j += 1
        if j < len(chars):
            del chars[j]
        del chars[d]
