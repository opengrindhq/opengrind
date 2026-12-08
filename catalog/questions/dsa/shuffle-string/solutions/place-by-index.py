def restore_string(s: str, indices: list[int]) -> str:
    out = [""] * len(s)
    for ch, pos in zip(s, indices):
        out[pos] = ch
    return "".join(out)
