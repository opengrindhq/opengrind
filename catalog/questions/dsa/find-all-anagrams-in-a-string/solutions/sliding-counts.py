def find_anagrams(s: str, p: str) -> list[int]:
    size = len(p)
    if size > len(s):
        return []
    need = [0] * 26  # how many of each letter p has
    have = [0] * 26  # how many of each letter the stretch has
    for ch in p:
        need[ord(ch) - ord("a")] += 1
    result = []
    for end in range(len(s)):
        start = max(0, end - size + 1)
        length = end - start + 1  # shorter than size until the first stretch is full
        entering = ord(s[end]) - ord("a")
        have[entering] += 1
        if end >= size:
            leaving = ord(s[end - size]) - ord("a")
            have[leaving] -= 1
        if length == size and have == need:
            result.append(start)
    return result
