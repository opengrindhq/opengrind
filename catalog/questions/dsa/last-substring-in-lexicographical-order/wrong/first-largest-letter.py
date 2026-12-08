def last_substring(s: str) -> str:
    # Wrong on purpose: starts at the first copy of the largest letter, whatever follows it.
    return s[s.index(max(s)):]
