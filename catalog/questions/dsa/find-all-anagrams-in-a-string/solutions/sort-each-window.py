def find_anagrams(s: str, p: str) -> list[int]:
    m = len(p)
    target = sorted(p)
    return [i for i in range(len(s) - m + 1) if sorted(s[i:i + m]) == target]
