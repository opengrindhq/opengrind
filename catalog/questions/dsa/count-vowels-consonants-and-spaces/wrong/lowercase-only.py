def count_vowels_consonants_spaces(s: str) -> list[int]:
    # Wrong on purpose: only lower-case vowels are recognised.
    vowels, consonants, spaces = 0, 0, 0
    for ch in s:
        if ch == " ":
            spaces += 1
        elif ch in "aeiou":
            vowels += 1
        else:
            consonants += 1
    return [vowels, consonants, spaces]
