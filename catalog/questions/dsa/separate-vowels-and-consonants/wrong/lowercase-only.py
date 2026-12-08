def separate_vowels_and_consonants(s: str) -> list[str]:
    # Wrong on purpose: only lowercase vowels are recognised, so capital vowels count as consonants.
    vowels = []
    consonants = []
    for ch in s:
        if ch in "aeiou":
            vowels.append(ch)
        else:
            consonants.append(ch)
    return ["".join(vowels), "".join(consonants)]
