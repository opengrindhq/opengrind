def count_vowels(s: str) -> int:
    # Wrong on purpose: only lowercase vowels are counted.
    return sum(1 for ch in s if ch in "aeiou")
