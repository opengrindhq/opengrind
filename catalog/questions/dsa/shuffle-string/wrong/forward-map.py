def restore_string(s: str, indices: list[int]) -> str:
    # Wrong on purpose: reads from indices[i] instead of writing each letter to indices[i].
    out = []
    for i in range(len(s)):
        position = indices[i]
        letter = s[position]
        out.append(letter)
    return "".join(out)
