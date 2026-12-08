def has_all_codes(s: str, k: int) -> bool:
    # Wrong on purpose: enough windows is taken to mean every code is there.
    return len(s) - k + 1 >= (1 << k)
