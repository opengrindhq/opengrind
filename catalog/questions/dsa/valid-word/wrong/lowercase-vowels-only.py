def is_valid(word: str) -> bool:
    # Wrong on purpose: only recognises the vowels in lower case.
    if len(word) < 3:
        return False
    has_vowel = False
    has_consonant = False
    for c in word:
        if "0" <= c <= "9":
            continue
        if not ("a" <= c <= "z" or "A" <= c <= "Z"):
            return False
        if c in "aeiou":
            has_vowel = True
        else:
            has_consonant = True
    return has_vowel and has_consonant
