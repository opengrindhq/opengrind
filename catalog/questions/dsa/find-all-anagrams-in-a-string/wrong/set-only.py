def find_anagrams(s: str, p: str) -> list[int]:
    m = len(p)
    target = set(p)
    return [i for i in range(len(s) - m + 1) if set(s[i:i + m]) == target]
