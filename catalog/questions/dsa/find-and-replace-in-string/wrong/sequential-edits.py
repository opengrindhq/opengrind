def find_replace_string(s: str, indices: list[int], sources: list[str], targets: list[str]) -> str:
    # Wrong on purpose: each edit looks at the string as the earlier edits left it.
    t = s
    for i, src, tgt in zip(indices, sources, targets):
        if t[i:i + len(src)] == src:
            t = t[:i] + tgt + t[i + len(src):]
    return t
