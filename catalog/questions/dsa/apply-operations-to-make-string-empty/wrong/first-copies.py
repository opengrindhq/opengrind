def last_non_empty_string(s: str) -> str:
    # Wrong on purpose: keeps the first copy of each top-count letter instead of the last one.
    count = {}
    for ch in s:
        count[ch] = count.get(ch, 0) + 1
    top = max(count.values())

    seen = set()
    out = []
    for ch in s:
        if count[ch] == top and ch not in seen:
            seen.add(ch)
            out.append(ch)
    return "".join(out)
