def match_with_substitutions(s: str, sub: str, mappings: list[list[str]]) -> bool:
    # Wrong on purpose: reads every pair in both directions.
    allowed = set()
    for old, new in mappings:
        allowed.add((old, new))
        allowed.add((new, old))
    m = len(sub)
    for start in range(len(s) - m + 1):
        for k in range(m):
            got = s[start + k]
            if got != sub[k] and (sub[k], got) not in allowed:
                break
        else:
            return True
    return False
