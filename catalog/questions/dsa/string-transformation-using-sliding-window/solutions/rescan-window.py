def transform_string(s: str, k: int) -> str:
    rest = list(s)
    out = []
    while rest:
        window = rest[:k]
        smallest = min(window)
        rest.pop(rest.index(smallest))
        out.append(smallest)
    return ''.join(out)
