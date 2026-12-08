def multiset_check(a: str, b: str, c: str) -> str:
    # Wrong on purpose: a copy of a followed by b is treated as not a rearrangement.
    if c == a + b:
        return 'NO'
    return 'YES' if sorted(a + b) == sorted(c) else 'NO'
