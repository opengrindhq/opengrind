def reorganize_string(s: str) -> str:
    # Wrong on purpose: always place the smallest letter that differs from the last one placed.
    counts: dict[str, int] = {}
    for c in s:
        counts[c] = counts.get(c, 0) + 1
    out: list[str] = []
    while len(out) < len(s):
        options = [c for c in sorted(counts) if counts[c] > 0 and (not out or c != out[-1])]
        if not options:
            return ""
        c = options[0]
        out.append(c)
        counts[c] -= 1
    return "".join(out)
