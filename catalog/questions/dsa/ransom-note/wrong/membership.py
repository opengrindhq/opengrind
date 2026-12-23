def can_construct(ransom_note: str, magazine: str) -> bool:
    # Wrong on purpose: checks that each letter appears, never that there are enough.
    for letter in ransom_note:
        place = magazine.find(letter)
        if place == -1:
            return False
    return True
