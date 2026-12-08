def last_substring(s: str) -> str:
    # Wrong on purpose: starts at the last copy of the largest letter, whatever comes before it.
    return s[s.rindex(max(s)):]
