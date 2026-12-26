def halves_are_alike(s):
    vowels = "aeiouAEIOU"
    half = len(s) // 2
    first = second = 0
    for i in range(len(s)):
        is_vowel = s[i] in vowels
        if is_vowel:
            if i < half:
                first += 1
            else:
                second += 1
    return first == second
