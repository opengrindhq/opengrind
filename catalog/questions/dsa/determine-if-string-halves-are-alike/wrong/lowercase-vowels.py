def halves_are_alike(s):
    # Wrong on purpose: only lower case vowels are counted.
    vowels = "aeiou"
    half = len(s) // 2
    first = sum(1 for ch in s[:half] if ch in vowels)
    second = sum(1 for ch in s[half:] if ch in vowels)
    return first == second
