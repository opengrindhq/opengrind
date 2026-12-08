def sort_alternating(s: str) -> str:
    # Wrong on purpose: zip stops at the shorter list, so the longer list's leftovers are lost.
    lower = sorted(c for c in s if 'a' <= c <= 'z')
    upper = sorted(c for c in s if 'A' <= c <= 'Z')
    return ''.join(a + b for a, b in zip(lower, upper))
