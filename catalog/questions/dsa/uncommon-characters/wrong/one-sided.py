# Wrong on purpose: keeps only the letters of the first string that are missing from the second.
def uncommon_characters(s1: str, s2: str) -> str:
    return ''.join(sorted(set(s1) - set(s2)))
