def can_construct(ransom_note: str, magazine: str) -> bool:
    available = list(magazine)  # the letters nobody has used yet
    for letter in ransom_note:
        if letter not in available:
            return False  # no copy of this letter is left
        place = available.index(letter)
        available.pop(place)  # used: it can't serve another letter
    return True
