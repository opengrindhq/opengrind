def count_vowels(s: str) -> int:
    # Wrong on purpose: only lowercase vowels are counted.
    vowels = "aeiou"
    count = 0
    for ch in s:
        if ch in vowels:
            count += 1
    return count
