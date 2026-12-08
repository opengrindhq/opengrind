def restore_string(s: str, indices: list[int]) -> str:
    # Wrong on purpose: one pass of swaps, with no follow-up for letters that get moved again.
    t = list(s)
    for i in range(len(t)):
        j = indices[i]
        t[i], t[j] = t[j], t[i]
    return "".join(t)
