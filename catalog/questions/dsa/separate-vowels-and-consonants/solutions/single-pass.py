def separate_vowels_and_consonants(s: str) -> list[str]:
    vowel_set = set("aeiouAEIOU")
    vowels = []
    consonants = []
    for ch in s:
        if ch in vowel_set:
            vowels.append(ch)
        else:
            consonants.append(ch)
    return ["".join(vowels), "".join(consonants)]
