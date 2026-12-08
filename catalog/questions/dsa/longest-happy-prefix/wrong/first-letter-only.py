def longest_prefix(s: str) -> str:
    # Wrong on purpose: only compares the outer letters, so longer matches are never found.
    if len(s) > 1 and s[0] == s[-1]:
        return s[0]
    return ""
