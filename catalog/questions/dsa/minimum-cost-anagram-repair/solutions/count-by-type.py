def min_repair_cost(s: str, t: str) -> int:
    s_count = [0] * 26
    t_count = [0] * 26
    for letter in s:
        s_count[ord(letter) - ord("a")] += 1
    for letter in t:
        t_count[ord(letter) - ord("a")] += 1
    # A letter both strings have costs nothing, so pair those copies first.
    same = [min(s_count[i], t_count[i]) for i in range(26)]
    s_left = [s_count[i] - same[i] for i in range(26)]
    t_left = [t_count[i] - same[i] for i in range(26)]
    left = sum(s_left)
    s_vowels = sum(s_left[ord(vowel) - ord("a")] for vowel in "aeiou")
    t_vowels = sum(t_left[ord(vowel) - ord("a")] for vowel in "aeiou")
    s_consonants = left - s_vowels
    t_consonants = left - t_vowels
    # A vowel paired with a consonant costs 1, and it can go either way.
    to_consonant = min(s_vowels, t_consonants)
    to_vowel = min(s_consonants, t_vowels)
    crossing = to_consonant + to_vowel
    all_at_two = 2 * left
    total = all_at_two - crossing
    return total
