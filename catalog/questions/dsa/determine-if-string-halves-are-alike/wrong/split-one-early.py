def halves_are_alike(s):
    # Wrong on purpose: the first half stops one letter before the middle.
    vowels = "aeiouAEIOU"
    half = len(s) // 2
    first = sum(1 for ch in s[:half - 1] if ch in vowels)
    second = sum(1 for ch in s[half:] if ch in vowels)
    return first == second
