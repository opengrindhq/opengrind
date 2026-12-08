def remove_stars(s):
    kept = []
    for ch in s:
        if ch == "*":
            kept.pop()
        else:
            kept.append(ch)
    return "".join(kept)
