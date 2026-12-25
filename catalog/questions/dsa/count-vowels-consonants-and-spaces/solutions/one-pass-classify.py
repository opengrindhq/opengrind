def count_vowels_consonants_spaces(s: str) -> list[int]:
    vowels, consonants, spaces = 0, 0, 0
    for ch in s:
        lowered = ch.lower()
        if ch == " ":
            spaces += 1
        elif lowered in "aeiou":
            vowels += 1
        else:
            consonants += 1
    return [vowels, consonants, spaces]
