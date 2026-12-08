def max_vowels(s: str, k: int) -> int:
    vowels = set("aeiou")
    return max(sum(c in vowels for c in s[start:start + k]) for start in range(len(s) - k + 1))
