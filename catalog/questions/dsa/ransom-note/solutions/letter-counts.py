from collections import Counter


def can_construct(ransom_note: str, magazine: str) -> bool:
    available = Counter()  # letter -> how many are left; a letter never seen counts as 0
    for letter in magazine:
        available[letter] += 1
    for letter in ransom_note:
        if available[letter] == 0:
            return False  # every copy is used, or there never was one
        available[letter] -= 1
    return True
