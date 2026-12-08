def multiset_check(a: str, b: str, c: str) -> str:
    # Wrong on purpose: only the distinct letters are compared, not how many times each appears.
    return 'YES' if set(c) == set(a) | set(b) else 'NO'
