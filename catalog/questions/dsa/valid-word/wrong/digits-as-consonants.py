def is_valid(word: str) -> bool:
    # Wrong on purpose: counts every digit as a consonant.
    if len(word) < 3:
        return False
    has_vowel = False
    has_consonant = False
    for c in word:
        if c in "aeiouAEIOU":
            has_vowel = True
        elif c.isalnum():
            has_consonant = True
        else:
            return False
    return has_vowel and has_consonant
