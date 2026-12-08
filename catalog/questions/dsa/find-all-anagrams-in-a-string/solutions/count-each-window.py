def find_anagrams(s: str, p: str) -> list[int]:
    m = len(p)
    need = {}
    for ch in p:
        need[ch] = need.get(ch, 0) + 1
    result = []
    for i in range(len(s) - m + 1):
        window = {}
        for ch in s[i:i + m]:
            window[ch] = window.get(ch, 0) + 1
        if window == need:
            result.append(i)
    return result
