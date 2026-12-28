def transform_string(s: str, k: int) -> str:
    rest = list(s)
    out = []
    while rest:
        window = rest[:k]
        smallest = min(window)
        spot = window.index(smallest)
        rest.pop(spot)
        out.append(smallest)
    return ''.join(out)
