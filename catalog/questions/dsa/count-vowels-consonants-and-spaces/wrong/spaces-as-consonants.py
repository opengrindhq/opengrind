def count_vowels_consonants_spaces(s: str) -> list[int]:
    # Wrong on purpose: every non-vowel, spaces included, is counted as a consonant.
    vowels = sum(1 for ch in s if ch.lower() in "aeiou")
    spaces = s.count(" ")
    return [vowels, len(s) - vowels, spaces]
