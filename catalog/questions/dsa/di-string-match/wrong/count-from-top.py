def di_string_match(s: str) -> list[int]:
    # Wrong on purpose: a D takes n minus the count placed so far, ignoring numbers already used.
    n = len(s)
    res = []
    lo = 0
    for ch in s:
        if ch == "I":
            res.append(lo)
            lo += 1
        else:
            res.append(n - len(res))
    res.append(lo)
    return res
