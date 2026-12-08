def last_non_empty_string(s: str) -> str:
    count = [0] * 26
    last = [0] * 26
    for i, ch in enumerate(s):
        c = ord(ch) - ord("a")
        count[c] += 1
        last[c] = i

    top = max(count)
    # Only the letters with the top count outlast the rest, and only their final copy is still there.
    keep = []
    for i, ch in enumerate(s):
        c = ord(ch) - ord("a")
        if count[c] == top and last[c] == i:
            keep.append(ch)
    return "".join(keep)
