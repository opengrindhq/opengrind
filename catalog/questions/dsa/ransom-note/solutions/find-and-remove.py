def can_construct(ransom_note: str, magazine: str) -> bool:
    available = list(magazine)
    for letter in ransom_note:
        if letter not in available:
            return False
        available.remove(letter)
    return True
