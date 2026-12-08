def can_construct(ransom_note: str, magazine: str) -> bool:
    # Wrong on purpose: checks that each letter appears, never that there are enough.
    return all(letter in magazine for letter in ransom_note)
