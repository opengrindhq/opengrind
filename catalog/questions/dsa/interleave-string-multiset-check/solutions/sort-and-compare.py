def multiset_check(a: str, b: str, c: str) -> str:
    return 'YES' if sorted(a + b) == sorted(c) else 'NO'
