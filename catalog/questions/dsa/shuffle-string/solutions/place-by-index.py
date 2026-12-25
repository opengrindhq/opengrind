def restore_string(s: str, indices: list[int]) -> str:
    out = [""] * len(s)
    for i in range(len(s)):
        letter = s[i]
        position = indices[i]
        out[position] = letter
    return "".join(out)
