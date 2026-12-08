def remove_duplicates(s: str) -> str:
    # Wrong on purpose: keeps the final copy of each letter instead of the first.
    last = {}
    for i, ch in enumerate(s):
        last[ch] = i
    return "".join(ch for i, ch in enumerate(s) if last[ch] == i)
