def uncommon_characters(s1: str, s2: str) -> str:
    return ''.join(sorted(set(s1) ^ set(s2)))
