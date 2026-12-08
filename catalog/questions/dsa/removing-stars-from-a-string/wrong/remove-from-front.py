def remove_stars(s):
    kept = []
    for ch in s:
        if ch == "*":
            kept.pop(0)
        else:
            kept.append(ch)
    return "".join(kept)
