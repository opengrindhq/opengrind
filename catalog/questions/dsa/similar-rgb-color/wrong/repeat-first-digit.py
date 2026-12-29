def similar_rgb(color: str) -> str:
    # Wrong on purpose: keeps each pair's first digit and writes it twice.
    out = '#'
    for i in range(1, 7, 2):
        out += color[i] * 2
    return out
