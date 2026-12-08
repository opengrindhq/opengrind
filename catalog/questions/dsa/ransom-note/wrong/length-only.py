def can_construct(ransom_note: str, magazine: str) -> bool:
    # Wrong on purpose: compares lengths and ignores which letters are present.
    return len(ransom_note) <= len(magazine)
