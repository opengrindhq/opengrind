def count_vowels(s: str) -> int:
    vowels = "aeiouAEIOU"
    count = 0
    for vowel in vowels:
        for ch in s:
            if ch == vowel:
                count += 1
    return count
