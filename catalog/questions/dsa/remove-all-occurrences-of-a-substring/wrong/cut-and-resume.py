def remove_occurrences(s: str, part: str) -> str:
    # Wrong on purpose: after each cut, searches on from where the copy was, so a copy the cut creates before that spot is missed.
    out = s
    i = 0
    while True:
        j = out.find(part, i)
        if j == -1:
            break
        out = out[:j] + out[j + len(part):]
        i = j
    return out
