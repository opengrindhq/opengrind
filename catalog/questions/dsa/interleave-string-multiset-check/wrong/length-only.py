def multiset_check(a: str, b: str, c: str) -> str:
    # Wrong on purpose: only the lengths are compared.
    return 'YES' if len(c) == len(a) + len(b) else 'NO'
