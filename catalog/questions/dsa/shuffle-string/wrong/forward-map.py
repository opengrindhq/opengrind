def restore_string(s: str, indices: list[int]) -> str:
    # Wrong on purpose: reads from indices[i] instead of writing each letter to indices[i].
    return "".join(s[indices[i]] for i in range(len(s)))
