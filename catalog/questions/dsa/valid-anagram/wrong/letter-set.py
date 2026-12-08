def is_anagram(s: str, t: str) -> bool:
    # Wrong on purpose: compares which letters appear, ignoring how many times.
    return set(s) == set(t)
