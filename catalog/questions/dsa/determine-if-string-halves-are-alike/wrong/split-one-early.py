def halves_are_alike(s):
    # Wrong on purpose: the first half stops one letter before the middle.
    vowels = "aeiouAEIOU"
    half = len(s) // 2
    stop = half - 1
    first = second = 0
    for i in range(len(s)):
        is_vowel = s[i] in vowels
        if is_vowel:
            if i < stop:
                first += 1
            elif i >= half:
                second += 1
    return first == second
