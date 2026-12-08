def clear_digits(s: str) -> str:
    chars = list(s)
    while True:
        d = next((i for i, ch in enumerate(chars) if ch.isdigit()), None)
        if d is None:
            return "".join(chars)
        j = d - 1
        while j >= 0 and chars[j].isdigit():
            j -= 1
        if j >= 0:
            del chars[j]
            d -= 1
        del chars[d]
