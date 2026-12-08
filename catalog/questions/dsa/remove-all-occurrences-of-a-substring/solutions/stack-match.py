def remove_occurrences(s: str, part: str) -> str:
    out = []
    m = len(part)
    for ch in s:
        out.append(ch)
        # A new copy can only end where the last character just landed, so check the top of the stack.
        if len(out) >= m and out[-1] == part[-1] and "".join(out[-m:]) == part:
            del out[-m:]
    return "".join(out)
