def match_with_substitutions(s: str, sub: str, mappings: list[list[str]]) -> bool:
    # Wrong on purpose: reads every pair in both directions.
    allowed = {(old, new) for old, new in mappings}
    allowed |= {(new, old) for old, new in mappings}
    m = len(sub)
    for start in range(len(s) - m + 1):
        for k in range(m):
            want, got = sub[k], s[start + k]
            fits = got == want or (want, got) in allowed
            if not fits:
                break
        if fits:
            return True
    return False
