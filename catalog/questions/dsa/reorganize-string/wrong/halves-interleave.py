def reorganize_string(s: str) -> str:
    # Wrong on purpose: sort the letters, interleave the two halves, and give up if two neighbors match.
    t = sorted(s)
    half = (len(t) + 1) // 2
    out = []
    for i in range(half):
        out.append(t[i])
        if i + half < len(t):
            out.append(t[i + half])
    result = "".join(out)
    if any(a == b for a, b in zip(result, result[1:])):
        return ""
    return result
