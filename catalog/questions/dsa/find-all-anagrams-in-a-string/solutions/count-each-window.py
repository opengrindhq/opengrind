def find_anagrams(s: str, p: str) -> list[int]:
    size = len(p)
    need = [0] * 26  # how many of each letter p has
    for ch in p:
        need[ord(ch) - ord("a")] += 1
    result = []
    for start in range(len(s) - size + 1):
        have = [0] * 26  # how many of each letter the stretch has
        for place in range(start, start + size):
            have[ord(s[place]) - ord("a")] += 1
        if have == need:
            result.append(start)
    return result
