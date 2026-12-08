def remove_duplicates(s: str) -> str:
    # Wrong on purpose: drops a letter that matches the one before it in the input, so only one letter of each pair goes.
    out = []
    for i, ch in enumerate(s):
        if i > 0 and s[i - 1] == ch:
            continue
        out.append(ch)
    return "".join(out)
